from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from PIL import Image, ImageDraw, ImageFont
from pathlib import Path

root=Path.cwd()
out=root/'Cahier_des_charges_Gestion_de_Clinique.docx'
logo_path=root/'emsi_signature.png'
# EMSI-inspired institutional signature (no logo asset was present in the repository)
im=Image.new('RGBA',(920,230),(255,255,255,0)); d=ImageDraw.Draw(im)
green='#16864A'; dark='#52616A'; orange='#E97828'
# simple group silhouette mark
d.ellipse((34,22,74,62),fill=green); d.ellipse((89,10,137,58),fill=green); d.ellipse((152,22,192,62),fill=green)
d.rounded_rectangle((22,55,84,110),radius=24,fill=green); d.rounded_rectangle((77,43,149,112),radius=28,fill=green); d.rounded_rectangle((142,55,204,110),radius=24,fill=green)
d.rectangle((30,119,202,177),fill=dark); d.polygon([(202,119),(218,119),(202,135)],fill=orange)
try: f=ImageFont.truetype('arial.ttf',38)
except: f=ImageFont.load_default()
d.text((45,126),'EMSI',font=f,fill='white')
try: f2=ImageFont.truetype('arial.ttf',27)
except: f2=ImageFont.load_default()
d.text((250,53),"ÉCOLE MAROCAINE DES SCIENCES DE L’INGÉNIEUR",font=f2,fill=green)
d.text((250,101),'HONORIS UNITED UNIVERSITIES',font=f2,fill=dark)
im.save(logo_path)

doc=Document(); sec=doc.sections[0]
sec.top_margin=Inches(.68); sec.bottom_margin=Inches(.65); sec.left_margin=Inches(.72); sec.right_margin=Inches(.72)
styles=doc.styles
for nm in ['Normal','Title','Heading 1','Heading 2','Heading 3']:
 s=styles[nm]; s.font.name='Aptos'; s._element.rPr.rFonts.set(qn('w:eastAsia'),'Aptos')
styles['Normal'].font.size=Pt(9.5); styles['Normal'].paragraph_format.space_after=Pt(4); styles['Normal'].paragraph_format.line_spacing=1.08
styles['Title'].font.size=Pt(26); styles['Title'].font.bold=True; styles['Title'].font.color.rgb=RGBColor(26,91,67)
styles['Heading 1'].font.size=Pt(16); styles['Heading 1'].font.bold=True; styles['Heading 1'].font.color.rgb=RGBColor(26,91,67)
styles['Heading 2'].font.size=Pt(12); styles['Heading 2'].font.bold=True; styles['Heading 2'].font.color.rgb=RGBColor(50,83,72)
# header/footer
header=sec.header.paragraphs[0]; header.alignment=WD_ALIGN_PARAGRAPH.RIGHT
r=header.add_run('EMSI  |  4IIR-19  |  Projet .NET'); r.font.size=Pt(8); r.font.color.rgb=RGBColor(100,110,108)
footer=sec.footer.paragraphs[0]; footer.alignment=WD_ALIGN_PARAGRAPH.CENTER
rr=footer.add_run('Cahier des charges — Gestion de clinique  •  10 décembre 2026'); rr.font.size=Pt(8); rr.font.color.rgb=RGBColor(100,110,108)

def shade(cell,color):
 tcPr=cell._tc.get_or_add_tcPr(); shd=OxmlElement('w:shd'); shd.set(qn('w:fill'),color); tcPr.append(shd)
def celltext(cell,text,bold=False,color=None,size=8.1):
 cell.text=''; p=cell.paragraphs[0]; p.paragraph_format.space_after=Pt(1); p.paragraph_format.space_before=Pt(1)
 r=p.add_run(text); r.bold=bold; r.font.size=Pt(size); r.font.name='Aptos'
 if color:r.font.color.rgb=RGBColor(*color)
 cell.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.CENTER

def table(headers,rows,widths=None,fs=8.1):
 t=doc.add_table(rows=1,cols=len(headers)); t.alignment=WD_TABLE_ALIGNMENT.CENTER; t.style='Table Grid'; t.autofit=False
 for j,h in enumerate(headers): shade(t.rows[0].cells[j],'195B43'); celltext(t.rows[0].cells[j],h,True,(255,255,255),fs)
 trPr=t.rows[0]._tr.get_or_add_trPr(); rep=OxmlElement('w:tblHeader'); rep.set(qn('w:val'),'true'); trPr.append(rep)
 for i,row in enumerate(rows):
  cells=t.add_row().cells
  for j,v in enumerate(row): celltext(cells[j],str(v),False,None,fs); 
  if i%2: 
   for c in cells: shade(c,'EEF4F0')
 if widths:
  for row in t.rows:
   for j,w in enumerate(widths): row.cells[j].width=Inches(w)
 doc.add_paragraph().paragraph_format.space_after=Pt(0)
 return t

def bullet(text): doc.add_paragraph(text,style='List Bullet')
def p(text='',boldlead=None):
 para=doc.add_paragraph()
 if boldlead and text.startswith(boldlead): para.add_run(boldlead).bold=True; para.add_run(text[len(boldlead):])
 else: para.add_run(text)
 return para

# COVER
p0=doc.add_paragraph(); p0.alignment=WD_ALIGN_PARAGRAPH.CENTER; p0.add_run().add_picture(str(logo_path),width=Inches(5.6))
for _ in range(2): doc.add_paragraph()
p0=doc.add_paragraph(); p0.alignment=WD_ALIGN_PARAGRAPH.CENTER
r=p0.add_run('CAHIER DES CHARGES'); r.bold=True; r.font.size=Pt(15); r.font.color.rgb=RGBColor(230,119,39)
t=doc.add_paragraph(style='Title'); t.alignment=WD_ALIGN_PARAGRAPH.CENTER; t.add_run('Application de gestion\nd’une clinique')
p0=doc.add_paragraph(); p0.alignment=WD_ALIGN_PARAGRAPH.CENTER
r=p0.add_run('Conception et réalisation d’un MVP web avec ASP.NET Core MVC'); r.font.size=Pt(13); r.font.color.rgb=RGBColor(81,99,93)
for _ in range(2): doc.add_paragraph()
table(['Élément','Détail'],[
 ['Établissement','École Marocaine des Sciences de l’Ingénieur (EMSI)'],['Classe','4IIR-19'],['Équipe projet','Manni Malak et Elorf Soumia'],['Date de remise du cahier des charges','10 décembre 2026'],['Date cible de livraison du projet','31 décembre 2026'],['Version','1.0 — document de cadrage']],[2.35,4.4],9)
p0=doc.add_paragraph(); p0.alignment=WD_ALIGN_PARAGRAPH.CENTER; p0.paragraph_format.space_before=Pt(14)
r=p0.add_run('Projet académique — Décembre 2026'); r.italic=True; r.font.size=Pt(9)
doc.add_page_break()

# 1
h=doc.add_heading('1. Présentation et contexte',level=1)
p('Le projet consiste à réaliser une application web de gestion de clinique permettant de centraliser les informations utiles au suivi administratif quotidien : patients, médecins, rendez-vous et consultations. Le dépôt fourni contient actuellement le socle ASP.NET Core MVC en .NET 10, sans modules métier intégrés. Le périmètre ci-dessous constitue donc la cible à construire pendant le calendrier convenu.')
doc.add_heading('1.1 Objectifs',level=2)
for s in ['Remplacer les suivis dispersés par des fiches et listes consultables depuis une interface unique.','Réduire les erreurs de saisie grâce à des formulaires validés et à des relations cohérentes entre les données.','Permettre à un utilisateur autorisé de rechercher et gérer les patients, médecins, rendez-vous et consultations.','Livrer une démonstration fonctionnelle, une base de données initialisée et une documentation de prise en main.']: bullet(s)
doc.add_heading('1.2 Utilisateurs visés',level=2)
table(['Profil','Besoins principaux'],[['Administrateur / secrétaire','Gérer les patients et les médecins, planifier et modifier les rendez-vous, consulter les listes.'],['Médecin','Consulter les rendez-vous qui le concernent et saisir le compte rendu d’une consultation.'],['Équipe projet / évaluateur','Lancer l’application, vérifier les parcours principaux et consulter la documentation.']],[1.65,5.1])
doc.add_heading('1.3 Périmètre fonctionnel du MVP',level=2)
table(['ID','Fonction','Description / critère d’acceptation'],[
 ['F01','Patients','Créer, consulter, modifier, rechercher et supprimer avec confirmation une fiche patient (identité, date de naissance, téléphone, adresse, notes pertinentes).'],
 ['F02','Médecins','Gérer les médecins (identité, spécialité, coordonnées, disponibilité indicative).'],
 ['F03','Rendez-vous','Créer et modifier un rendez-vous lié à un patient et à un médecin; afficher la date, l’heure, le motif et le statut; empêcher un doublon de créneau pour un même médecin si la règle est retenue.'],
 ['F04','Consultations','Consulter un rendez-vous et enregistrer date, observations et diagnostic; le rendez-vous peut passer au statut « réalisé ».'],
 ['F05','Recherche et listes','Afficher des listes paginables ou filtrables par nom/date/statut dans la mesure du temps disponible.'],
 ['F06','Validation et navigation','Contrôler les champs requis, les formats usuels, les dates et les relations; afficher des messages clairs et une navigation cohérente.'],
 ['F07','Accès','Authentification simple et rôles si le temps le permet; à défaut, démonstration en environnement local documentée.']],[.48,1.25,5.02],7.6)

doc.add_heading('2. Besoins non fonctionnels et limites',level=1)
table(['Thème','Exigence du projet'],[
 ['Technologie','C# et ASP.NET Core MVC (.NET 10 tel que configuré dans le dépôt), Razor, Entity Framework Core; base SQL Server LocalDB ou SQL Server selon disponibilité.'],
 ['Architecture','Séparation modèles, contrôleurs, vues et accès aux données; migrations versionnées; configuration sensible hors du dépôt.'],
 ['Ergonomie','Interface en français, navigation lisible sur ordinateur, formulaires avec libellés, retours après action et messages de validation.'],
 ['Qualité','Build reproductible, données de démonstration, scénarios de vérification consignés et absence d’erreurs bloquantes sur les parcours retenus.'],
 ['Sécurité et confidentialité','Jeu de données fictif uniquement; limiter l’accès aux écrans, éviter d’exposer des secrets. L’application est un prototype académique et n’est pas destinée au traitement de données médicales réelles.'],
 ['Sauvegarde','Fournir la procédure de création/réinitialisation de la base et un jeu de données de démonstration.'],
 ['Limites explicites','Pas de facturation, assurance, pharmacie, laboratoire, hospitalisation, téléconsultation, notifications externes ni déploiement de production dans le MVP.']],[1.35,5.4],8)
p('Hypothèse à confirmer par l’équipe : la base retenue sera celle que les deux postes de développement peuvent lancer facilement. Si SQL Server n’est pas disponible sur l’un des postes, le choix de SQLite pourra être adopté avant la fin du Sprint 2 et documenté.')

doc.add_heading('3. Livrables et critères de réussite',level=1)
table(['Livrable','Contenu attendu','Échéance'],[
 ['Cahier des charges','Périmètre, exigences, répartition, risques et planning validés par l’équipe.','10/12/2026'],
 ['Application MVP','Code source compilable, interface et modules retenus, migrations et données fictives.','31/12/2026'],
 ['Documentation technique','Prérequis, configuration, lancement, initialisation de la base et comptes de démonstration le cas échéant.','31/12/2026'],
 ['Dossier de validation','Scénarios vérifiés, résultats, anomalies connues et captures d’écran utiles à la démonstration.','31/12/2026'],
 ['Démonstration finale','Parcours patient → rendez-vous → consultation et présentation des choix techniques.','31/12/2026']],[1.25,4.25,1.25],8)
for s in ['Les parcours prioritaires fonctionnent avec des données de démonstration cohérentes.','Les relations patient, médecin, rendez-vous et consultation sont persistées en base.','Les formulaires signalent les erreurs sans perte silencieuse de données.','L’équipe peut installer, lancer et présenter le projet à partir de la documentation.']: bullet(s)

doc.add_heading('4. Répartition des responsabilités',level=1)
table(['Membre','Responsabilités principales','Livrables dont elle est pilote'],[
 ['Manni Malak','Pilotage du périmètre et du suivi; conception de la base et des entités; modèles, DbContext, migrations; modules patients et médecins; intégration et cohérence globale.','Modèle de données, migrations, écrans CRUD patients/médecins, intégration de la version finale.'],
 ['Elorf Soumia','Conception des parcours et de l’interface; contrôleurs/vues des rendez-vous et consultations; validations côté interface; recherche et présentation; rédaction du guide utilisateur et préparation de la démonstration.','Écrans rendez-vous/consultations, validations, guide utilisateur, support de démonstration.'],
 ['Travail commun','Revue croisée du code, décisions de périmètre, configuration de lancement, contrôle de la base, vérification des scénarios, résolution des anomalies bloquantes et présentation.','Cahier des charges, application intégrée, dossier de validation, soutenance/démonstration.']],[1.15,3.15,2.45],7.8)
p('Règle de collaboration : chaque fonctionnalité est relue par l’autre membre avant intégration. Les changements de schéma de base, routes ou noms de propriétés sont annoncés à l’équipe avant modification afin d’éviter les conflits. La répartition peut être ajustée si une dépendance technique ralentit un sprint, en conservant une charge globale équilibrée.')

doc.add_heading('5. Organisation et méthode de travail',level=1)
for s in ['Cadence : sprints courts avec un point d’avancement quotidien de 10 minutes les jours travaillés et une revue à la fin de chaque sprint.','Suivi : tableau partagé À faire / En cours / À vérifier / Terminé; chaque tâche possède un responsable, un résultat attendu et une estimation.','Gestion du code : dépôt Git commun, branches courtes par fonctionnalité, commits fréquents et fusion après revue croisée.','Définition de terminé : fonctionnalité intégrée, compilation réussie, parcours vérifié manuellement, validation documentée et code poussé dans la branche principale.','Priorité : sécuriser d’abord la persistance, les patients, les médecins et la création des rendez-vous; garder authentification avancée et options de confort en priorité secondaire.']: bullet(s)

doc.add_heading('6. Planning des sprints et charges',level=1)
p('La charge indiquée est une estimation de travail effectif par personne, répartie sur les jours de travail de la période. La disponibilité réelle des membres et les contraintes de cours ne sont pas précisées; le planning suppose environ 2 h par personne et par jour au Sprint 1, puis 4 h par personne et par jour sur les jours ouvrés des sprints de réalisation.')
table(['Sprint / période','Objectif et tâches communes','Manni Malak','Elorf Soumia','Charge / personne'],[
 ['Sprint 1\n03–09 déc.','Cadrer le MVP; inventorier le socle; écrire les cas d’usage, exigences et risques; remettre le cahier avant le 10/12.','03–04 : inspecter la structure MVC et proposer les entités.\n07–09 : formaliser périmètre, critères d’acceptation et relire le document.','03–04 : décrire les parcours et besoins d’interface.\n07–09 : rédiger exigences fonctionnelles, planning et vérifier cohérence du cahier.','4 j × 2 h = 8 h'],
 ['Sprint 2\n10–16 déc.','Conception et socle : modèle de données, choix/connexion BD, migrations, navigation et maquettes fonctionnelles.','Concevoir Patient, Médecin, RendezVous, Consultation; configurer DbContext, connexion et migration initiale.','Établir les vues et parcours, structure du layout; préparer contrôleurs/vues rendez-vous; valider messages et règles de formulaire.','5 j × 4 h = 20 h'],
 ['Sprint 3\n17–23 déc.','Réaliser le cœur métier et intégrer les parcours prioritaires avec données fictives.','CRUD patients et médecins; recherche simple; relier les entités et gérer erreurs de persistance.','CRUD rendez-vous, statuts et consultations; relier patient/médecin; formulaires et messages de validation.','5 j × 4 h = 20 h'],
 ['Sprint 4\n24–30 déc.','Stabiliser, compléter l’interface, revoir le code, vérifier les scénarios et préparer la documentation finale.','Corriger anomalies données; vérifier migrations et cohérence; revue croisée; intégrer et préparer version candidate.','Améliorer listes/filtrage et ergonomie; vérifier parcours; rédiger guide de lancement et support de démonstration.','5 j × 4 h = 20 h'],
 ['Livraison\n31 déc.','Geler la version, lancer les scénarios essentiels, présenter le MVP, archiver code et livrables.','Vérifier compilation, base et parcours principal; présenter architecture et données.','Vérifier guide et parcours utilisateur; présenter rendez-vous/consultation et captures.','1 j × 4 h = 4 h']],[.9,2.05,1.7,1.7,.85],7.1)
p('Total prévisionnel : 72 heures par personne, soit 144 heures pour l’équipe. Les estimations couvrent la conception, le développement, l’intégration, la vérification et la documentation. Le 31 décembre est une journée de livraison et de correction finale; les fonctions optionnelles doivent être arrêtées au profit des parcours prioritaires si un retard apparaît.')

doc.add_heading('7. Risques, dépendances et réponses',level=1)
table(['Risque / dépendance','Effet possible','Réponse prévue'],[
 ['Délai très court entre cadrage et livraison','Réduction du temps de finition et d’intégration.','Geler le MVP après le Sprint 1; maintenir une liste de fonctions secondaires; intégrer chaque semaine.'],
 ['Environnement SQL Server non disponible sur un poste','Blocage des migrations ou divergences entre machines.','Valider le moteur de base au Sprint 2; partager les instructions; adopter un moteur léger commun si nécessaire.'],
 ['Conflits lors du travail parallèle','Régressions ou perte de temps en fusion.','Découper par modules, convenir des interfaces de données, effectuer des revues et fusionner régulièrement.'],
 ['Charge de cours / disponibilités inconnues','Moins d’heures disponibles que les estimations.','Suivre les heures et avancement chaque semaine; re-prioriser immédiatement; protéger le parcours MVP.'],
 ['Données de santé sensibles','Risque de divulgation ou d’usage inadapté.','N’utiliser que des données fictives; limiter le projet à une démonstration académique locale.']],[1.7,2.05,2.75],7.8)

doc.add_heading('8. Validation et approbation de l’équipe',level=1)
p('Ce cahier sert de référence commune pour le développement. Tout changement important du périmètre, de la charge ou d’une date est consigné par les deux membres avant d’être appliqué au planning.')
table(['Membre','Nom','Date et signature'],[['Étudiante 1','Manni Malak',''],['Étudiante 2','Elorf Soumia','']],[1.35,2.5,2.7],8.5)
p('Date de préparation : 10 décembre 2026. Établissement : EMSI. Classe : 4IIR-19.')

doc.core_properties.title='Cahier des charges — Gestion de clinique'; doc.core_properties.subject='Projet ASP.NET Core MVC, classe 4IIR-19'; doc.core_properties.author='Manni Malak et Elorf Soumia'
doc.save(out)
print(out)
