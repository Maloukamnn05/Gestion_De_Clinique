"""Build the printable UML dossier from the SVG diagrams in renders/."""

from pathlib import Path

from reportlab.lib import colors
from reportlab.lib.pagesizes import A3, landscape
from reportlab.lib.utils import ImageReader, simpleSplit
from reportlab.pdfgen import canvas
from reportlab.graphics import renderPDF
from svglib.svglib import svg2rlg


ROOT = Path(__file__).resolve().parent
OUTPUT = ROOT / "Dossier_UML_Gestion_De_Clinique.pdf"
LOGO = ImageReader(str(ROOT / "renders" / "logo-emsi-officiel.png"))
PAGE_W, PAGE_H = landscape(A3)

NAVY = colors.HexColor("#102A36")
TEAL = colors.HexColor("#167B73")
CYAN = colors.HexColor("#44BDD0")
INK = colors.HexColor("#18313B")
MUTED = colors.HexColor("#687B82")
LIGHT = colors.HexColor("#F4F7F6")
BORDER = colors.HexColor("#E3EBE9")

DIAGRAMS = [
    ("01-cas-utilisation", "Diagramme de cas d’utilisation",
     "Objectif et acteurs. Ce modèle présente les services offerts par l’application au personnel connecté. L’administrateur administre les comptes, les fiches professionnelles et les pointages, sans accès aux dossiers de santé. La secrétaire gère les informations administratives des patients, les rendez-vous et l’annuaire ; le médecin consulte son agenda et saisit les comptes rendus ; l’assistant médical consulte les informations permises par son rôle. Tous choisissent un profil et s’authentifient. Le serveur vérifie l’appartenance réelle du compte à ce rôle et impose un changement de mot de passe lors du premier accès si le compte le requiert."),
    ("02-classes-metier", "Diagramme de classes métier",
     "Classes et associations. Patient et Doctor sont les référents d’Appointment : chacun peut être associé à plusieurs rendez-vous. Un rendez-vous a un statut (Planned, Confirmed, Completed, Cancelled ou Missed) et peut avoir zéro ou un compte rendu Consultation. ClinicUser et IdentityRole représentent les comptes et les rôles, associés en plusieurs-à-plusieurs par Identity. Un compte peut avoir un StaffProfile ; le profil médecin peut référencer une entrée Doctor. Le profil contient date d’entrée, contrat, spécialité et état actif ; il peut porter plusieurs pointages, au plus un par date. AdministrativeNotes est une note administrative facultative et ne doit pas contenir de diagnostic."),
    ("03-modele-relationnel", "Modèle relationnel simplifié",
     "Tables et intégrité. Les clés primaires identifient les lignes et les clés étrangères relient les patients, médecins, rendez-vous, consultations, utilisateurs, profils RH et pointages. AspNetUserRoles porte l’association plusieurs-à-plusieurs des comptes et rôles ; les autres tables Identity sont volontairement résumées. La table Patients comporte la note AdministrativeNotes, distincte des informations cliniques. Les contraintes uniques garantissent une consultation maximum par rendez-vous, un profil par compte, un lien unique vers un médecin lorsqu’il est renseigné et un pointage par personne et date. Un index filtré interdit deux rendez-vous non annulés/non manqués pour le même médecin au même instant."),
    ("04-composants", "Diagramme de composants",
     "Architecture applicative. Le navigateur envoie les requêtes aux vues Razor et aux contrôleurs MVC. Les contrôleurs exécutent les opérations métier, les contrôles [Authorize] et les vérifications propres au rôle. ASP.NET Core Identity gère l’authentification, les mots de passe, les comptes, les rôles et les verrouillages. ClinicDbContext et Entity Framework Core réalisent les opérations persistantes vers SQL Server. L’initialiseur prépare les rôles et ne crée les comptes de démarrage que si les secrets sont configurés localement. Les contrôles d’accès sont exécutés côté serveur ; la navigation visuelle seule ne sécurise pas les données."),
    ("05-deploiement", "Diagramme de déploiement",
     "Environnement d’exécution. Le navigateur du poste utilisateur communique avec l’application ASP.NET Core MVC, compilée pour .NET 10, qui utilise SQL Server et la base GestionCliniqueDb. Le profil HTTPS local écoute sur localhost:7070 (le profil HTTP utilise 5184). La chaîne de connexion par défaut s’appuie sur l’authentification Windows de SQL Server ; chaque membre exécute les scripts sur son instance locale. Les mots de passe de démonstration se configurent via .NET User Secrets et ne sont pas versionnés. Le diagramme décrit le développement local prévu, pas un hébergement de production."),
    ("06-activite-rendez-vous", "Activité : planifier un rendez-vous",
     "Scénario et règles. La secrétaire choisit un patient, un médecin, une date, une heure et un motif. Le serveur valide les champs obligatoires, puis recherche un conflit avec un rendez-vous du même médecin au même instant, sauf s’il est annulé ou manqué. Si le formulaire et le créneau sont valides, la nouvelle entrée est enregistrée au statut Planned et une confirmation est affichée. Sinon, le système retourne le formulaire avec les erreurs afin que la secrétaire le corrige. L’index unique en base protège aussi contre une création concurrente."),
    ("07-sequence-authentification", "Séquence : authentification et premier accès",
     "Échanges et contrôles. Après le choix du rôle et la saisie de l’e-mail et du mot de passe, AccountController demande l’authentification à Identity, qui vérifie le compte et son empreinte de mot de passe dans SQL Server. Le contrôleur compare ensuite le rôle sélectionné aux rôles réellement attribués. Une différence provoque la fermeture de la session. Si MustChangePassword vaut vrai, l’utilisateur doit confirmer son ancien mot de passe et en choisir un nouveau ; Identity met à jour l’empreinte et le drapeau, puis le compte accède au tableau de bord. Des échecs répétés peuvent déclencher le verrouillage temporaire."),
    ("08-sequence-rendez-vous-consultation", "Séquence : rendez-vous et compte rendu",
     "Cycle de prise en charge. La secrétaire soumet le rendez-vous ; le contrôleur vérifie le formulaire et le créneau avant l’enregistrement. Le médecin authentifié ouvre son agenda filtré à son profil professionnel. À la fin de la visite, il crée un compte rendu avec observations et diagnostic. Le système refuse une seconde consultation liée au même rendez-vous ; en cas de succès, il enregistre la consultation, marque le rendez-vous Completed et redirige vers le dossier patient. Le dossier rassemble les rendez-vous et comptes rendus. La saisie est réservée au médecin associé ; la consultation suit les droits de rôle."),
    ("09-sequence-pointage", "Séquence : enregistrer un pointage",
     "Sécurité et intégrité. L’administrateur sélectionne une date, un profil professionnel actif, un statut (présent, retard, absent ou congé), les heures éventuelles et une note. Le contrôleur applique l’autorisation Administrateur, valide les valeurs et vérifie qu’aucun pointage n’existe déjà pour cette personne et cette date. Si les contrôles passent, le pointage est enregistré. Lorsqu’un enregistrement existe déjà, l’écran redirige vers sa modification au lieu de créer un doublon. La contrainte unique en base garantit aussi cette règle."),
]


def draw_cover(pdf: canvas.Canvas) -> None:
    pdf.setFillColor(NAVY)
    pdf.rect(0, 0, PAGE_W, PAGE_H, fill=1, stroke=0)
    pdf.setFillColor(colors.white)
    pdf.roundRect(64, PAGE_H - 252, PAGE_W - 128, 178, 18, fill=1, stroke=0)
    pdf.drawImage(LOGO, 85, PAGE_H - 235, width=PAGE_W - 170, height=145,
                  preserveAspectRatio=True, anchor="c", mask="auto")
    pdf.setFillColor(CYAN)
    pdf.roundRect(66, PAGE_H - 307, 126, 27, 8, fill=1, stroke=0)
    pdf.setFillColor(NAVY)
    pdf.setFont("Helvetica-Bold", 11)
    pdf.drawCentredString(129, PAGE_H - 298, "PROJET DOTNET")
    pdf.setFillColor(colors.white)
    pdf.setFont("Helvetica-Bold", 36)
    pdf.drawString(66, PAGE_H - 365, "Dossier des modèles UML")
    pdf.setFillColor(colors.HexColor("#BBD5DA"))
    pdf.setFont("Helvetica", 19)
    pdf.drawString(66, PAGE_H - 402, "Application de gestion de clinique")
    pdf.setFillColor(colors.white)
    pdf.setFont("Helvetica", 15)
    for y, text in ((190, "Équipe : Manni Malak et Elorf Soumia"),
                    (160, "Classe : 4IIR-19"), (130, "Date : 14 décembre 2026")):
        pdf.drawString(66, y, text)
    pdf.setFillColor(colors.HexColor("#BBD5DA"))
    pdf.setFont("Helvetica", 10)
    pdf.drawString(66, 65, "Modèles établis à partir du code et du schéma SQL du projet.")
    pdf.showPage()


def draw_diagram(pdf: canvas.Canvas, stem: str, title: str, description: str) -> None:
    pdf.setFillColor(LIGHT)
    pdf.rect(0, 0, PAGE_W, PAGE_H, fill=1, stroke=0)
    pdf.setFillColor(NAVY)
    pdf.rect(0, PAGE_H - 66, PAGE_W, 66, fill=1, stroke=0)
    pdf.setFillColor(CYAN)
    pdf.rect(0, PAGE_H - 66, 7, 66, fill=1, stroke=0)
    pdf.setFillColor(colors.white)
    pdf.setFont("Helvetica-Bold", 16)
    for index, line in enumerate(simpleSplit(title, "Helvetica-Bold", 16, PAGE_W - 250)[:2]):
        pdf.drawString(40, PAGE_H - 31 - 19 * index, line)
    pdf.setFillColor(colors.white)
    pdf.roundRect(PAGE_W - 195, PAGE_H - 54, 165, 42, 8, fill=1, stroke=0)
    pdf.drawImage(LOGO, PAGE_W - 187, PAGE_H - 51, width=149, height=36,
                  preserveAspectRatio=True, anchor="c", mask="auto")
    pdf.setFillColor(MUTED)
    pdf.setFont("Helvetica-Bold", 8)
    pdf.drawString(45, PAGE_H - 87, "MODÈLE UML  ·  GESTION DE CLINIQUE  ·  EMSI  ·  4IIR-19")

    card_x, card_y, card_w, card_h = 42, 174, PAGE_W - 84, PAGE_H - 260
    pdf.setFillColor(colors.white)
    pdf.setStrokeColor(BORDER)
    pdf.roundRect(card_x, card_y, card_w, card_h, 12, fill=1, stroke=1)
    drawing = svg2rlg(str(ROOT / "renders" / f"{stem}.svg"))
    scale = min((card_w - 40) / drawing.width, (card_h - 40) / drawing.height)
    drawing.scale(scale, scale)
    renderPDF.draw(drawing, pdf,
                   card_x + (card_w - drawing.width * scale) / 2,
                   card_y + (card_h - drawing.height * scale) / 2)

    pdf.setFillColor(TEAL)
    pdf.roundRect(42, 43, 5, 112, 2, fill=1, stroke=0)
    pdf.setFont("Helvetica-Bold", 10)
    pdf.drawString(58, 139, "DÉTAILS ET LECTURE")
    pdf.setFillColor(INK)
    pdf.setFont("Helvetica", 9.4)
    for index, line in enumerate(simpleSplit(description, "Helvetica", 9.4, PAGE_W - 130)):
        pdf.drawString(58, 120 - 13 * index, line)
    pdf.setStrokeColor(BORDER)
    pdf.line(42, 31, PAGE_W - 42, 31)
    pdf.setFillColor(MUTED)
    pdf.setFont("Helvetica", 8)
    pdf.drawString(42, 17, "Sources éditables : docs/UML/*.puml · Guide complet : Explications_detaillees.md · Données fictives.")
    pdf.showPage()


def main() -> None:
    pdf = canvas.Canvas(str(OUTPUT), pagesize=(PAGE_W, PAGE_H))
    pdf.setTitle("Dossier UML — Gestion de clinique EMSI")
    pdf.setAuthor("Manni Malak et Elorf Soumia — 4IIR-19")
    draw_cover(pdf)
    for diagram in DIAGRAMS:
        draw_diagram(pdf, *diagram)
    pdf.save()
    print(f"PDF generated: {OUTPUT}")


if __name__ == "__main__":
    main()
