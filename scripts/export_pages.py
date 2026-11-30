"""Export the public bakery catalogue to GitHub Pages' /docs folder."""
from __future__ import annotations

import html
import shutil
import sqlite3
from pathlib import Path
from urllib.parse import urlsplit

ROOT = Path(__file__).resolve().parents[1]
DATABASE = ROOT / "Pierres" / "pierres.db"
OUTPUT = ROOT / "docs"


def escaped(value: object) -> str:
    return html.escape(str(value or ""), quote=True)


def public_image(value: str | None) -> str | None:
    if not value:
        return None
    parsed = urlsplit(value)
    return value if parsed.scheme in {"http", "https"} and parsed.netloc else None


def render() -> str:
    if not DATABASE.is_file():
        raise SystemExit(f"Local catalogue not found: {DATABASE}")

    with sqlite3.connect(f"file:{DATABASE.as_posix()}?mode=ro", uri=True) as db:
        db.row_factory = sqlite3.Row
        treats = db.execute(
            "SELECT TreatId, Type, ImageUrl, Ingredients, PriceCents FROM Treats ORDER BY Type"
        ).fetchall()
        flavors = db.execute("SELECT FlavorId, Type FROM Flavors ORDER BY Type").fetchall()
        links = db.execute(
            "SELECT tf.TreatId, tf.FlavorId FROM TreatFlavor tf"
        ).fetchall()

    flavor_names = {row["FlavorId"]: row["Type"] for row in flavors}
    treat_names = {row["TreatId"]: row["Type"] for row in treats}
    flavors_by_treat: dict[int, list[str]] = {key: [] for key in treat_names}
    treats_by_flavor: dict[int, list[str]] = {key: [] for key in flavor_names}
    for link in links:
        if link["TreatId"] in flavors_by_treat and link["FlavorId"] in treats_by_flavor:
            flavors_by_treat[link["TreatId"]].append(flavor_names[link["FlavorId"]])
            treats_by_flavor[link["FlavorId"]].append(treat_names[link["TreatId"]])

    cards = []
    for treat in treats:
        name = escaped(treat["Type"])
        image_url = public_image(treat["ImageUrl"])
        image = (
            f'<img class="card-img-top treat-card-image" src="{escaped(image_url)}" alt="{name}" loading="lazy">'
            if image_url
            else '<div class="treat-card-image treat-card-placeholder" aria-hidden="true"><i class="bi bi-cake2"></i></div>'
        )
        price = f'${treat["PriceCents"] / 100:.2f}' if treat["PriceCents"] > 0 else "Price coming soon"
        linked = ", ".join(escaped(value) for value in sorted(flavors_by_treat[treat["TreatId"]]))
        flavor_line = f'<p class="text-muted small mb-2">{linked}</p>' if linked else ""
        ingredients = escaped(treat["Ingredients"])
        ingredient_line = f'<p class="small treat-ingredients mb-0"><strong>Ingredients:</strong> {ingredients}</p>' if ingredients else ""
        cards.append(
            '<div class="col-12 col-sm-6 col-lg-4"><article class="card h-100 treat-card">'
            f'{image}<div class="card-body"><h3 class="h5 card-title">{name}</h3>'
            f'<p class="fw-semibold mb-2">{price}</p>{flavor_line}{ingredient_line}'
            '</div></article></div>'
        )
    cards_html = '<div class="row g-4">' + "".join(cards) + "</div>" if cards else (
        '<div class="empty-state text-center py-5 px-3">'
        '<i class="bi bi-bag-heart empty-icon" aria-hidden="true"></i>'
        '<h3 class="h4 mt-3">No treats yet</h3><p>The catalogue is ready for its first treat.</p></div>'
    )

    flavor_cards = []
    for flavor in flavors:
        linked = ", ".join(escaped(value) for value in sorted(treats_by_flavor[flavor["FlavorId"]]))
        description = f"Found in: {linked}" if linked else "No treats linked yet"
        flavor_cards.append(
            '<div class="col-12 col-sm-6 col-lg-4"><div class="card h-100 treat-card p-4">'
            f'<h3 class="h5">{escaped(flavor["Type"])}</h3><p class="mb-0 text-muted">{description}</p>'
            '</div></div>'
        )
    flavors_html = '<div class="row g-4">' + "".join(flavor_cards) + "</div>" if flavor_cards else (
        '<p class="text-muted">No flavors yet.</p>'
    )

    return f'''<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <meta name="description" content="Browse treats, flavors, and ingredients in Pierre's Bakery Catalogue.">
  <title>Pierre's Bakery Catalogue</title>
  <link rel="icon" href="assets/img/logo.png">
  <link rel="stylesheet" href="assets/lib/bootstrap/bootstrap.min.css">
  <link rel="stylesheet" href="assets/lib/bootstrap-icons/bootstrap-icons.min.css">
  <link rel="stylesheet" href="assets/css/style.css">
</head>
<body>
  <header class="site-header">
    <nav class="container d-flex flex-wrap align-items-center justify-content-between gap-3 py-3" aria-label="Main navigation">
      <a class="site-brand" href="#top"><i class="bi bi-cake2" aria-hidden="true"></i> Pierre's Bakery Catalogue</a>
      <div class="d-flex flex-wrap gap-2">
        <a class="nav-link" href="#top"><i class="bi bi-house-door" aria-hidden="true"></i> Home</a>
        <a class="nav-link" href="#treats"><i class="bi bi-bag-heart" aria-hidden="true"></i> Treats</a>
        <a class="nav-link" href="#flavors"><i class="bi bi-stars" aria-hidden="true"></i> Flavors</a>
      </div>
    </nav>
  </header>
  <main id="top" class="container py-4 py-md-5">
    <section class="hero-card card border-0 shadow-sm overflow-hidden">
      <div class="row g-0 align-items-center">
        <div class="col-md-7 p-4 p-sm-5">
          <p class="eyebrow mb-3">BAKERY CATALOGUE</p>
          <h1 class="display-5 fw-bold mb-3">Pierre's Bakery Catalogue</h1>
          <p class="lead mb-4">Browse the bakery. Discover treats, flavors, and ingredients.</p>
          <div class="d-flex flex-wrap gap-2">
            <a class="btn btn-primary" href="#treats"><i class="bi bi-bag-heart" aria-hidden="true"></i> Browse treats</a>
            <a class="btn btn-outline-primary" href="#flavors"><i class="bi bi-stars" aria-hidden="true"></i> Explore flavors</a>
          </div>
        </div>
        <div class="col-md-5 logo-panel p-4 p-sm-5 d-flex align-items-center justify-content-center">
          <img src="assets/img/logo.png" class="img-fluid" alt="Pierre's bakery logo">
        </div>
      </div>
    </section>
    <section id="treats" class="content-card card border-0 shadow-sm p-4 p-sm-5 mt-4" aria-labelledby="treats-heading">
      <p class="eyebrow mb-2">FRESH FROM THE CATALOGUE</p>
      <h2 id="treats-heading" class="h2 mb-4">All treats</h2>
      {cards_html}
    </section>
    <section id="flavors" class="content-card card border-0 shadow-sm p-4 p-sm-5 mt-4" aria-labelledby="flavors-heading">
      <p class="eyebrow mb-2">DISCOVER THE FLAVORS</p>
      <h2 id="flavors-heading" class="h2 mb-4">Flavors</h2>
      {flavors_html}
    </section>
    <p class="text-muted small mt-4 mb-0">This public preview shows the catalogue. Account, cart, and checkout features are in the .NET app.</p>
  </main>
</body>
</html>
'''


def main() -> None:
    OUTPUT.mkdir(exist_ok=True)
    (OUTPUT / "index.html").write_text(render(), encoding="utf-8")
    (OUTPUT / ".nojekyll").write_text("", encoding="utf-8")
    assets = OUTPUT / "assets"
    files = {
        ROOT / "Pierres/wwwroot/img/logo.png": assets / "img/logo.png",
        ROOT / "Pierres/wwwroot/css/style.css": assets / "css/style.css",
        ROOT / "Pierres/wwwroot/lib/bootstrap/bootstrap.min.css": assets / "lib/bootstrap/bootstrap.min.css",
        ROOT / "Pierres/wwwroot/lib/bootstrap-icons/bootstrap-icons.min.css": assets / "lib/bootstrap-icons/bootstrap-icons.min.css",
        ROOT / "Pierres/wwwroot/lib/bootstrap-icons/fonts/bootstrap-icons.woff": assets / "lib/bootstrap-icons/fonts/bootstrap-icons.woff",
        ROOT / "Pierres/wwwroot/lib/bootstrap-icons/fonts/bootstrap-icons.woff2": assets / "lib/bootstrap-icons/fonts/bootstrap-icons.woff2",
    }
    for source, destination in files.items():
        destination.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, destination)
    print(f"Exported {OUTPUT / 'index.html'}")


if __name__ == "__main__":
    main()
