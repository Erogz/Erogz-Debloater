// Site translations. English lives in the HTML; only the other four are listed.
// Order per entry: Turkish, French, Spanish, German.

const LANGS = ["en", "tr", "fr", "es", "de"];
const ORDER = ["tr", "fr", "es", "de"];

const TEXT = {
  "Skip to content": ["İçeriğe geç", "Aller au contenu", "Saltar al contenido", "Zum Inhalt springen"],
  "How it works": ["Nasıl çalışır", "Fonctionnement", "Cómo funciona", "So funktioniert es"],
  "Updates": ["Güncellemeler", "Mises à jour", "Actualizaciones", "Updates"],
  "Plan and journal": ["Plan ve günlük", "Plan et journal", "Plan y registro", "Plan und Journal"],
  "Safety": ["Güvenlik", "Sécurité", "Seguridad", "Sicherheit"],
  "FAQ": ["SSS", "FAQ", "Preguntas", "FAQ"],
  "Download": ["İndir", "Télécharger", "Descargar", "Herunterladen"],
  "Language": ["Dil", "Langue", "Idioma", "Sprache"],
  "Sections": ["Bölümler", "Sections", "Secciones", "Abschnitte"],

  "Windows 11, cleaned up. Every change is shown before it runs, backed up, and written to a journal that can put it back.": [
    "Windows 11, temizlenmiş. Her değişiklik çalışmadan önce gösterilir, yedeklenir ve geri alabilen bir günlüğe yazılır.",
    "Windows 11, nettoyé. Chaque changement est affiché avant d'être appliqué, sauvegardé et écrit dans un journal qui peut le rétablir.",
    "Windows 11, limpio. Cada cambio se muestra antes de ejecutarse, se respalda y se escribe en un registro que puede restaurarlo.",
    "Windows 11, aufgeräumt. Jede Änderung wird vor dem Ausführen gezeigt, gesichert und in ein Journal geschrieben, das sie zurücknehmen kann."
  ],
  "Download for Windows 11": ["Windows 11 için indir", "Télécharger pour Windows 11", "Descargar para Windows 11", "Für Windows 11 herunterladen"],
  "Portable zip, 145 MB. No installer. Windows 11 x64.": [
    "Taşınabilir zip, 145 MB. Kurulum yok. Windows 11 x64.",
    "Zip portable, 145 Mo. Aucun installateur. Windows 11 x64.",
    "Zip portátil, 145 MB. Sin instalador. Windows 11 x64.",
    "Portables Zip, 145 MB. Kein Installer. Windows 11 x64."
  ],
  "90 tweaks": ["90 tweak", "90 tweaks", "90 tweaks", "90 Tweaks"],
  "5 languages": ["5 dil", "5 langues", "5 idiomas", "5 Sprachen"],
  "MIT license": ["MIT lisansı", "Licence MIT", "Licencia MIT", "MIT-Lizenz"],

  "See plan, backup and undo in 33 seconds.": [
    "Plan, yedek ve geri almayı 33 saniyede gör.",
    "Plan, sauvegarde et retour arrière en 33 secondes.",
    "Plan, copia de seguridad y deshacer en 33 segundos.",
    "Plan, Backup und Rückgängig in 33 Sekunden."
  ],
  "A 33 second walkthrough, from the plan preview to the restored state. The on-screen text is English.": [
    "Plan önizlemesinden geri yüklenmiş duruma kadar 33 saniyelik bir tur. Görüntüdeki metinler İngilizcedir.",
    "Un aperçu de 33 secondes, de la prévisualisation du plan à l'état restauré. Les textes à l'écran sont en anglais.",
    "Un recorrido de 33 segundos, desde la vista previa del plan hasta el estado restaurado. Los textos en pantalla están en inglés.",
    "Ein 33-Sekunden-Rundgang vom Plan bis zum wiederhergestellten Zustand. Die Texte im Bild sind auf Englisch."
  ],
  "33 seconds · 1080p · English on-screen text": [
    "33 saniye · 1080p · İngilizce ekran metni",
    "33 secondes · 1080p · textes à l'écran en anglais",
    "33 segundos · 1080p · textos en pantalla en inglés",
    "33 Sekunden · 1080p · englische Bildtexte"
  ],
  "Open the MP4": ["MP4'ü aç", "Ouvrir le MP4", "Abrir el MP4", "MP4 öffnen"],
  "Overview video": [
    "Erogz Debloater tanıtım videosu",
    "Vidéo de présentation d'Erogz Debloater",
    "Vídeo de presentación de Erogz Debloater",
    "Erogz Debloater Übersichtsvideo"
  ],

  "Windows 11 post-install setup": [
    "Windows 11 kurulum sonrası",
    "Configuration après installation de Windows 11",
    "Configuración posterior a la instalación de Windows 11",
    "Windows 11 Post-Install-Einrichtung"
  ],
  "All": ["Tümü", "Tout", "Todo", "Alle"],
  "Privacy": ["Gizlilik", "Confidentialité", "Privacidad", "Datenschutz"],
  "System": ["Sistem", "Système", "Sistema", "System"],
  "Apps": ["Uygulamalar", "Applications", "Aplicaciones", "Apps"],
  "Explorer": ["Explorer", "Explorateur", "Explorador", "Explorer"],
  "Search": ["Arama", "Recherche", "Búsqueda", "Suche"],
  "Gaming": ["Oyun", "Jeux", "Juegos", "Gaming"],
  "Advanced": ["Gelişmiş", "Avancé", "Avanzado", "Erweitert"],
  "Every tweak in the catalog": ["Katalogdaki her tweak", "Chaque tweak du catalogue", "Cada tweak del catálogo", "Jeder Tweak im Katalog"],
  "Search tweaks": ["Tweak ara", "Rechercher un tweak", "Buscar tweaks", "Tweaks suchen"],
  "Essentials": ["Temel", "Essentiels", "Esenciales", "Wesentlich"],
  "Preferences": ["Tercihler", "Préférences", "Preferencias", "Präferenzen"],
  "Recommended is proven and safe · Caution changes behaviour · Risky weakens security": [
    "Önerilen = kanıtlı ve güvenli · Dikkat = davranışı değiştirir · Riskli = güvenliği zayıflatır",
    "Recommandé = prouvé et sûr · Attention = change le comportement · Risqué = affaiblit la sécurité",
    "Recomendado = probado y seguro · Precaución = cambia el comportamiento · Arriesgado = debilita la seguridad",
    "Empfohlen = belegt und sicher · Vorsicht = ändert das Verhalten · Riskant = schwächt die Sicherheit"
  ],
  "Changes to apply": ["Uygulanacak değişiklikler", "Changements à appliquer", "Cambios por aplicar", "Änderungen zum Anwenden"],
  "Disable a leftover telemetry service": [
    "Kalan telemetri servisini kapat",
    "Désactiver un service de télémétrie restant",
    "Desactivar un servicio de telemetría sobrante",
    "Übrig gebliebenen Telemetriedienst deaktivieren"
  ],
  "Recommended": ["Önerilen", "Recommandé", "Recomendado", "Empfohlen"],
  "Disables the WAP push message service used by telemetry.": [
    "Telemetrinin kullandığı WAP push mesaj servisini kapatır.",
    "Désactive le service de messages WAP utilisé par la télémétrie.",
    "Desactiva el servicio de mensajes WAP que usa la telemetría.",
    "Deaktiviert den WAP-Push-Dienst, den die Telemetrie nutzt."
  ],
  "Recommended change": ["Önerilen değişiklik", "Changement recommandé", "Cambio recomendado", "Empfohlene Änderung"],
  "Restrict Delivery Optimization to HTTP": [
    "Teslimat İyileştirmesini HTTP ile sınırla",
    "Limiter l'optimisation de livraison au HTTP",
    "Restringir la optimización de entrega a HTTP",
    "Übermittlungsoptimierung auf HTTP beschränken"
  ],
  "Caution": ["Dikkat", "Attention", "Precaución", "Vorsicht"],
  "Stops updates from being shared with other PCs on your network.": [
    "Güncellemelerin ağdaki diğer bilgisayarlarla paylaşılmasını durdurur.",
    "Empêche le partage des mises à jour avec d'autres PC du réseau.",
    "Evita que las actualizaciones se compartan con otros PC de la red.",
    "Verhindert, dass Updates mit anderen PCs im Netzwerk geteilt werden."
  ],
  "Align the taskbar to the left": [
    "Görev çubuğunu sola hizala",
    "Aligner la barre des tâches à gauche",
    "Alinear la barra de tareas a la izquierda",
    "Taskleiste nach links ausrichten"
  ],
  "Personal choice": ["Kişisel tercih", "Choix personnel", "Elección personal", "Persönliche Wahl"],
  "Icon position is a matter of taste.": [
    "Simge konumu zevk meselesi.",
    "La position des icônes est une question de goût.",
    "La posición de los iconos es cuestión de gusto.",
    "Die Position der Symbole ist Geschmackssache."
  ],
  "Your call": ["Senin tercihin", "À vous de choisir", "Tú decides", "Deine Wahl"],
  "Nothing selected": ["Hiçbir tweak seçilmedi", "Rien de sélectionné", "Nada seleccionado", "Nichts ausgewählt"],
  "78 of 90 already applied": [
    "90 tweak'in 78'i zaten uygulandı",
    "78 tweaks sur 90 déjà appliqués",
    "78 de 90 ya aplicados",
    "78 von 90 bereits angewendet"
  ],
  "Undo last run": ["Son çalışmayı geri al", "Annuler la dernière exécution", "Deshacer la última ejecución", "Letzten Lauf rückgängig machen"],
  "Show plan": ["Planı göster", "Afficher le plan", "Mostrar plan", "Plan anzeigen"],
  "Apply": ["Uygula", "Appliquer", "Aplicar", "Anwenden"],

  "Nothing happens silently.": ["Hiçbir şey sessizce olmaz.", "Rien ne se passe en silence.", "Nada ocurre en silencio.", "Nichts passiert still."],
  "The same four steps run on every change, from a single registry value to a package removal.": [
    "Tek bir registry değerinden paket kaldırmaya kadar her değişiklikte aynı dört adım çalışır.",
    "Les mêmes quatre étapes pour chaque changement, d'une valeur de registre à la suppression d'un paquet.",
    "Los mismos cuatro pasos en cada cambio, desde un valor de registro hasta quitar un paquete.",
    "Dieselben vier Schritte bei jeder Änderung, von einem Registry-Wert bis zum Entfernen eines Pakets."
  ],
  "Preview": ["Önizle", "Aperçu", "Vista previa", "Vorschau"],
  "Current value and target sit side by side, before anything is written.": [
    "Mevcut değer ve hedef, hiçbir şey yazılmadan önce yan yana durur.",
    "La valeur actuelle et la cible sont côte à côte, avant toute écriture.",
    "El valor actual y el objetivo están lado a lado antes de escribir nada.",
    "Aktueller Wert und Ziel stehen nebeneinander, bevor etwas geschrieben wird."
  ],
  "Back up": ["Yedekle", "Sauvegarder", "Respaldar", "Sichern"],
  "A restore point is requested and the affected registry keys are exported.": [
    "Geri yükleme noktası istenir ve etkilenen registry anahtarları dışa aktarılır.",
    "Un point de restauration est demandé et les clés de registre concernées sont exportées.",
    "Se pide un punto de restauración y se exportan las claves de registro afectadas.",
    "Ein Wiederherstellungspunkt wird angefordert und die betroffenen Registry-Schlüssel werden exportiert."
  ],
  "One action at a time, with the result written to the journal as it finishes.": [
    "Her seferinde tek işlem; sonuç bittiğinde günlüğe yazılır.",
    "Une action à la fois, avec le résultat écrit dans le journal dès qu'elle se termine.",
    "Una acción a la vez, con el resultado escrito en el registro al terminar.",
    "Eine Aktion nach der anderen, das Ergebnis wird sofort ins Journal geschrieben."
  ],
  "Undo": ["Geri al", "Annuler", "Deshacer", "Rückgängig"],
  "Revert one tweak or the whole run. The journal keeps the before state.": [
    "Tek bir tweaki veya tüm çalışmayı geri al. Günlük önceki durumu saklar.",
    "Annulez un tweak ou toute l'exécution. Le journal garde l'état précédent.",
    "Revierte un tweak o toda la ejecución. El registro guarda el estado anterior.",
    "Einen Tweak oder den ganzen Lauf zurücknehmen. Das Journal behält den vorherigen Zustand."
  ],

  "Updates, three ways.": ["Güncellemeler, üç yol.", "Mises à jour, trois façons.", "Actualizaciones, tres formas.", "Updates, drei Wege."],
  "The same catalog and the same undo. Pick the pace, switch profiles later, and every value stays in the journal.": [
    "Aynı katalog, aynı geri alma. Hızı seç, profilleri sonra değiştir; her değer günlükte kalır.",
    "Le même catalogue et le même retour arrière. Choisissez le rythme, changez de profil plus tard, chaque valeur reste dans le journal.",
    "El mismo catálogo y el mismo deshacer. Elige el ritmo, cambia de perfil después y cada valor queda en el registro.",
    "Derselbe Katalog und dasselbe Rückgängigmachen. Wähle das Tempo, wechsle später das Profil, jeder Wert bleibt im Journal."
  ],
  "Balanced": ["Dengeli", "Équilibré", "Equilibrado", "Ausgewogen"],
  "Wait for the first fixes": ["İlk düzeltmeleri bekle", "Attendre les premiers correctifs", "Esperar los primeros arreglos", "Auf die ersten Korrekturen warten"],
  "Feature updates wait 365 days and quality updates wait 4 days. Monthly security patches still arrive.": [
    "Özellik güncellemeleri 365 gün, kalite güncellemeleri 4 gün bekler. Aylık güvenlik yamaları gelmeye devam eder.",
    "Les mises à jour de fonctionnalités attendent 365 jours, celles de qualité 4 jours. Les correctifs de sécurité mensuels arrivent toujours.",
    "Las actualizaciones de características esperan 365 días y las de calidad 4 días. Los parches de seguridad mensuales siguen llegando.",
    "Funktionsupdates warten 365 Tage, Qualitätsupdates 4 Tage. Monatliche Sicherheitspatches kommen weiterhin."
  ],
  "Feature updates": ["Özellik güncellemeleri", "Mises à jour de fonctionnalités", "Actualizaciones de características", "Funktionsupdates"],
  "365 days": ["365 gün", "365 jours", "365 días", "365 Tage"],
  "Quality updates": ["Kalite güncellemeleri", "Mises à jour de qualité", "Actualizaciones de calidad", "Qualitätsupdates"],
  "4 days": ["4 gün", "4 jours", "4 días", "4 Tage"],
  "Driver offers": ["Sürücü teklifleri", "Pilotes proposés", "Controladores", "Treiberangebote"],
  "Off": ["Kapalı", "Désactivé", "Desactivado", "Aus"],
  "Windows default": ["Windows varsayılanı", "Valeurs Windows", "Valores de Windows", "Windows-Standard"],
  "Safe": ["Güvenli", "Sûr", "Seguro", "Sicher"],
  "Hand it back to Windows": ["Windows'a geri bırak", "Rendre la main à Windows", "Devolver el control a Windows", "An Windows zurückgeben"],
  "Removes the values this app sets and puts the update service start types back.": [
    "Bu uygulamanın yazdığı değerleri siler ve güncelleme servislerinin başlangıç türlerini geri koyar.",
    "Supprime les valeurs définies par cette app et rétablit les types de démarrage des services de mise à jour.",
    "Quita los valores que define esta app y restaura los tipos de inicio de los servicios de actualización.",
    "Entfernt die von dieser App gesetzten Werte und stellt die Starttypen der Updatedienste wieder her."
  ],
  "Policies": ["Politikalar", "Stratégies", "Directivas", "Richtlinien"],
  "Removed": ["Kaldırıldı", "Supprimées", "Quitadas", "Entfernt"],
  "Services": ["Servisler", "Services", "Servicios", "Dienste"],
  "Restored": ["Geri yüklendi", "Rétablis", "Restaurados", "Wiederhergestellt"],
  "Scheduled tasks": ["Zamanlanmış görevler", "Tâches planifiées", "Tareas programadas", "Geplante Aufgaben"],
  "Untouched": ["Değişmedi", "Intactes", "Sin tocar", "Unberührt"],
  "Disabled": ["Kapalı", "Désactivé", "Desactivado", "Deaktiviert"],
  "Risky": ["Riskli", "Risqué", "Arriesgado", "Riskant"],
  "Only when you mean it": ["Gerçekten istediğinde", "Seulement si vous le voulez vraiment", "Solo si lo dices en serio", "Nur wenn du es ernst meinst"],
  "Stops the update services and the automatic update policy. Security patches stop until you restore defaults.": [
    "Güncelleme servislerini ve otomatik güncelleme politikasını durdurur. Varsayılanlara dönene kadar güvenlik yamaları gelmez.",
    "Arrête les services de mise à jour et la stratégie de mise à jour automatique. Les correctifs de sécurité s'arrêtent jusqu'au retour aux valeurs par défaut.",
    "Detiene los servicios de actualización y la directiva de actualización automática. Los parches de seguridad se detienen hasta que restaures los valores predeterminados.",
    "Stoppt die Updatedienste und die Richtlinie für automatische Updates. Sicherheitspatches stoppen, bis du die Standardwerte wiederherstellst."
  ],
  "Security updates": ["Güvenlik güncellemeleri", "Correctifs de sécurité", "Actualizaciones de seguridad", "Sicherheitsupdates"],
  "None": ["Yok", "Aucun", "Ninguna", "Keine"],
  "Where it lives": ["Bulunduğu yer", "Emplacement", "Dónde está", "Speicherort"],
  "Journal": ["Günlük", "Journal", "Registro", "Journal"],
  "Work or school devices may be managed by your organization. Check before removing update policies.": [
    "İş veya okul cihazları kuruluşun tarafından yönetiliyor olabilir. Güncelleme politikalarını kaldırmadan önce kontrol et.",
    "Les appareils professionnels ou scolaires peuvent être gérés par votre organisation. Vérifiez avant de supprimer des stratégies.",
    "Los equipos de trabajo o escuela pueden estar gestionados por tu organización. Compruébalo antes de quitar directivas.",
    "Arbeits- oder Schulgeräte können von deiner Organisation verwaltet werden. Prüfe das, bevor du Update-Richtlinien entfernst."
  ],

  "Two records, one for each direction.": ["İki kayıt, iki yön.", "Deux traces, une pour chaque sens.", "Dos registros, uno por cada dirección.", "Zwei Aufzeichnungen, eine für jede Richtung."],
  "The plan is what will happen. The journal is what did. Both are plain data you can read.": [
    "Plan ne olacağını gösterir. Günlük ne olduğunu. İkisi de okuyabileceğin düz veridir.",
    "Le plan montre ce qui va se passer. Le journal montre ce qui s'est passé. Les deux sont des données lisibles.",
    "El plan es lo que pasará. El registro es lo que pasó. Ambos son datos que puedes leer.",
    "Der Plan zeigt, was passieren wird. Das Journal zeigt, was passiert ist. Beides sind lesbare Daten."
  ],
  "Plan": ["Plan", "Plan", "Plan", "Plan"],
  "2 changes": ["2 değişiklik", "2 changements", "2 cambios", "2 Änderungen"],
  "Automatic": ["Otomatik", "Automatique", "Automático", "Automatisch"],
  "Shown before anything is touched.": ["Hiçbir şeye dokunulmadan önce gösterilir.", "Affiché avant toute modification.", "Se muestra antes de tocar nada.", "Wird gezeigt, bevor etwas angefasst wird."],
  "applied": ["uygulandı", "appliqué", "aplicado", "angewendet"],
  "present": ["var", "présent", "presente", "vorhanden"],
  "removed": ["kaldırıldı", "supprimé", "eliminado", "entfernt"],
  "Flushed line by line. A crash still leaves usable undo data.": [
    "Satır satır yazılır. Çökme olsa bile geri alma verisi kullanılabilir kalır.",
    "Écrit ligne par ligne. Même après un plantage, le retour arrière reste utilisable.",
    "Se escribe línea a línea. Un fallo aún deja datos útiles para deshacer.",
    "Zeile für Zeile geschrieben. Auch nach einem Absturz bleiben brauchbare Rückgängig-Daten."
  ],

  "Scanned, unsigned, and honest about it.": ["Tarandı, imzasız ve bunu saklamıyor.", "Analysé, non signé et honnête à ce sujet.", "Analizado, sin firmar y honesto al respecto.", "Geprüft, unsigniert und ehrlich darüber."],
  "The 1.5.0 release asset has been through VirusTotal. The binary is not code signed, so SmartScreen may still ask once. Both facts are written down instead of hidden.": [
    "1.5.0 sürüm dosyası VirusTotal'den geçti. İkili kod imzalı değil, bu yüzden SmartScreen bir kez sorabilir. İki gerçek de saklanmadan yazılı.",
    "L'archive 1.5.0 est passée par VirusTotal. Le binaire n'est pas signé, SmartScreen peut donc demander une fois. Les deux faits sont écrits, pas cachés.",
    "El archivo 1.5.0 pasó por VirusTotal. El binario no está firmado, así que SmartScreen puede preguntar una vez. Ambos hechos se escriben en vez de ocultarse.",
    "Das 1.5.0-Archiv wurde von VirusTotal geprüft. Die Binärdatei ist nicht signiert, SmartScreen kann einmal fragen. Beide Fakten stehen da, statt versteckt zu werden."
  ],
  "VirusTotal reports no detections for the 1.5.0 asset.": [
    "VirusTotal, 1.5.0 dosyası için tespit bildirmiyor.",
    "VirusTotal ne signale aucune détection pour l'archive 1.5.0.",
    "VirusTotal no detecta nada en el archivo 1.5.0.",
    "VirusTotal meldet für das 1.5.0-Archiv keine Treffer."
  ],
  "One GitHub request a day checks for a new version. Nothing else leaves the machine.": [
    "Günde bir GitHub isteği yeni sürüm var mı diye bakar. Makineden başka bir şey çıkmaz.",
    "Une requête GitHub par jour vérifie une nouvelle version. Rien d'autre ne quitte la machine.",
    "Una petición diaria a GitHub comprueba si hay una versión nueva. Nada más sale de la máquina.",
    "Eine GitHub-Anfrage pro Tag prüft auf eine neue Version. Sonst verlässt nichts den Rechner."
  ],
  "Read the VirusTotal report": ["VirusTotal raporunu oku", "Lire le rapport VirusTotal", "Leer el informe de VirusTotal", "VirusTotal-Bericht lesen"],
  "Last scanned release": ["Son taranan sürüm", "Dernière version analysée", "Última versión analizada", "Zuletzt geprüfte Version"],
  "detections reported for the 1.5.0 asset": [
    "1.5.0 dosyası için bildirilen tespit",
    "détections signalées pour l'archive 1.5.0",
    "detecciones notificadas para el archivo 1.5.0",
    "gemeldete Treffer für das 1.5.0-Archiv"
  ],
  "Scanned asset": ["Taranan dosya", "Archive analysée", "Archivo analizado", "Geprüftes Archiv"],
  "Version": ["Sürüm", "Version", "Versión", "Version"],
  "Code signature": ["Kod imzası", "Signature de code", "Firma de código", "Codesignatur"],
  "May warn once": ["Bir kez uyarabilir", "Peut avertir une fois", "Puede avisar una vez", "Kann einmal warnen"],
  "Current download": ["Mevcut indirme", "Téléchargement actuel", "Descarga actual", "Aktueller Download"],
  "Scanned on VirusTotal on 9 December 2026. The binary is still unsigned, so SmartScreen may ask once.": [
    "9 Aralık 2026'da VirusTotal'de tarandı. İkili hâlâ imzasız, SmartScreen bir kez sorabilir.",
    "Analysé sur VirusTotal le 9 décembre 2026. Le binaire n'est toujours pas signé, SmartScreen peut demander une fois.",
    "Analizado en VirusTotal el 9 de diciembre de 2026. El binario sigue sin firmar, SmartScreen puede preguntar una vez.",
    "Am 9. Dezember 2026 auf VirusTotal geprüft. Die Binärdatei ist weiterhin unsigniert, SmartScreen kann einmal fragen."
  ],

  "Questions that decide an install.": ["Kuruluma karar veren sorular.", "Les questions qui décident d'une installation.", "Preguntas que deciden una instalación.", "Fragen, die eine Installation entscheiden."],
  "Kept short. The full detail lives in the repository.": ["Kısa tutuldu. Ayrıntılar depoda.", "Gardé court. Le détail complet est dans le dépôt.", "Breves. El detalle completo está en el repositorio.", "Kurz gehalten. Die vollständigen Details stehen im Repository."],
  "Can I undo a change?": ["Bir değişikliği geri alabilir miyim?", "Puis-je annuler un changement ?", "¿Puedo deshacer un cambio?", "Kann ich eine Änderung rückgängig machen?"],
  "Yes. Every tweak has a revert path, and each applied change is written to the journal with its before and after value. Undo one tweak or the whole last run from Settings. Before the first change, the app also asks Windows for a restore point and exports the registry keys it will touch.": [
    "Evet. Her tweak'in geri alma yolu var ve uygulanan her değişiklik önceki ve sonraki değeriyle günlüğe yazılır. Tek bir tweaki veya son çalışmanın tamamını Ayarlar'dan geri al. İlk değişiklikten önce uygulama Windows'tan geri yükleme noktası ister ve dokunacağı registry anahtarlarını dışa aktarır.",
    "Oui. Chaque tweak a un chemin de retour, et chaque changement appliqué est écrit dans le journal avec sa valeur avant et après. Annulez un tweak ou toute la dernière exécution depuis les paramètres. Avant le premier changement, l'app demande un point de restauration à Windows et exporte les clés de registre concernées.",
    "Sí. Cada tweak tiene una ruta de reversión y cada cambio aplicado se escribe en el registro con su valor anterior y posterior. Deshaz un tweak o toda la última ejecución desde Ajustes. Antes del primer cambio, la app pide un punto de restauración a Windows y exporta las claves de registro que tocará.",
    "Ja. Jeder Tweak hat einen Rückweg, und jede angewendete Änderung wird mit ihrem Wert davor und danach ins Journal geschrieben. Einen Tweak oder den ganzen letzten Lauf in den Einstellungen zurücknehmen. Vor der ersten Änderung fordert die App einen Wiederherstellungspunkt von Windows an und exportiert die betroffenen Registry-Schlüssel."
  ],
  "What happens to tweaks that weaken security?": ["Güvenliği zayıflatan tweak'lere ne olur?", "Que deviennent les tweaks qui affaiblissent la sécurité ?", "¿Qué pasa con los tweaks que debilitan la seguridad?", "Was passiert mit Tweaks, die die Sicherheit schwächen?"],
  "They stay in the Advanced category, off by default, never part of Select recommended, and each one carries a warning. Windows Update, Defender, SmartScreen and UAC are not weakened by any recommended tweak.": [
    "Gelişmiş kategorisinde kalır, varsayılan olarak kapalıdır, Select recommended'a hiç girmez ve her biri uyarı taşır. Önerilen hiçbir tweak Windows Update, Defender, SmartScreen veya UAC'yi zayıflatmaz.",
    "Ils restent dans la catégorie Avancé, désactivés par défaut, jamais dans Select recommended, et chacun porte un avertissement. Aucun tweak recommandé n'affaiblit Windows Update, Defender, SmartScreen ou UAC.",
    "Siguen en la categoría Avanzado, desactivados por defecto, nunca en Select recommended y cada uno lleva un aviso. Ningún tweak recomendado debilita Windows Update, Defender, SmartScreen ni UAC.",
    "Sie bleiben in der Kategorie Erweitert, standardmäßig aus, nie in Select recommended, und jeder trägt eine Warnung. Kein empfohlener Tweak schwächt Windows Update, Defender, SmartScreen oder UAC."
  ],
  "Does it send anything anywhere?": ["Bir yere bir şey gönderiyor mu?", "Envoie-t-il quelque chose quelque part ?", "¿Envía algo a algún sitio?", "Sendet es etwas irgendwohin?"],
  "No telemetry and no account. The app makes one request a day to the public GitHub API to see whether a newer release exists, then caches the answer for 24 hours. It stays silent when the request fails.": [
    "Telemetri yok, hesap yok. Uygulama günde bir kez herkese açık GitHub API'sine yeni sürüm var mı diye bakar ve yanıtı 24 saat önbelleğe alır. İstek başarısız olursa sessiz kalır.",
    "Aucune télémétrie et aucun compte. L'app fait une requête par jour à l'API publique GitHub pour voir si une version plus récente existe, puis garde la réponse 24 heures. Elle reste silencieuse en cas d'échec.",
    "Sin telemetría y sin cuenta. La app hace una petición al día a la API pública de GitHub para ver si hay una versión más nueva y guarda la respuesta 24 horas. Se queda callada si falla.",
    "Keine Telemetrie und kein Konto. Die App fragt einmal pro Tag die öffentliche GitHub-API ab, ob eine neuere Version existiert, und speichert die Antwort 24 Stunden. Bei einem Fehler bleibt sie still."
  ],
  "Which Windows versions work?": ["Hangi Windows sürümleri çalışır?", "Quelles versions de Windows fonctionnent ?", "¿Qué versiones de Windows funcionan?", "Welche Windows-Versionen funktionieren?"],
  "Windows 11 x64. The app asks for administrator rights at launch, because package removal, services and machine registry keys need them. There is no installer and nothing is written to Program Files.": [
    "Windows 11 x64. Uygulama açılışta yönetici hakları ister çünkü paket kaldırma, servisler ve makine registry anahtarları bunları gerektirir. Kurulum yok ve Program Files'a hiçbir şey yazılmaz.",
    "Windows 11 x64. L'app demande les droits d'administrateur au lancement, car la suppression de paquets, les services et les clés de registre machine en ont besoin. Pas d'installateur et rien n'est écrit dans Program Files.",
    "Windows 11 x64. La app pide derechos de administrador al iniciar, porque quitar paquetes, los servicios y las claves de registro de máquina los necesitan. No hay instalador y no se escribe nada en Program Files.",
    "Windows 11 x64. Die App fordert beim Start Administratorrechte an, weil Paketentfernung, Dienste und Maschinen-Registry-Schlüssel sie brauchen. Es gibt keinen Installer und nichts wird in Program Files geschrieben."
  ],
  "Where do settings and journals live?": ["Ayarlar ve günlükler nerede durur?", "Où vivent les paramètres et les journaux ?", "¿Dónde viven los ajustes y los registros?", "Wo liegen Einstellungen und Journale?"],
  "Unzip it and run it.": ["Aç ve çalıştır.", "Décompressez et lancez.", "Descomprime y ejecuta.", "Entpacken und starten."],
  "One folder, one exe. The first launch asks for administrator rights and offers a restore point before anything changes.": [
    "Tek klasör, tek exe. İlk açılış yönetici hakları ister ve bir şey değişmeden önce geri yükleme noktası önerir.",
    "Un dossier, un exe. Le premier lancement demande les droits d'administrateur et propose un point de restauration avant tout changement.",
    "Una carpeta, un exe. El primer inicio pide derechos de administrador y ofrece un punto de restauración antes de cambiar nada.",
    "Ein Ordner, eine Exe. Der erste Start fordert Administratorrechte an und bietet einen Wiederherstellungspunkt, bevor etwas geändert wird."
  ],
  "Download 1.6.0 for Windows": ["Windows için 1.6.0 indir", "Télécharger 1.6.0 pour Windows", "Descargar 1.6.0 para Windows", "1.6.0 für Windows herunterladen"],
  "Portable zip, 145 MB. The binary is unsigned, so SmartScreen may ask once.": [
    "Taşınabilir zip, 145 MB. İkili imzasız, SmartScreen bir kez sorabilir.",
    "Zip portable, 145 Mo. Le binaire n'est pas signé, SmartScreen peut demander une fois.",
    "Zip portátil, 145 MB. El binario no está firmado, SmartScreen puede preguntar una vez.",
    "Portables Zip, 145 MB. Die Binärdatei ist unsigniert, SmartScreen kann einmal fragen."
  ],
  "All releases": ["Tüm sürümler", "Toutes les versions", "Todas las versiones", "Alle Versionen"],
  "Source": ["Kaynak", "Source", "Código", "Quellcode"],
  "Platform": ["Platform", "Plateforme", "Plataforma", "Plattform"],
  "Admin": ["Yönetici", "Admin", "Administrador", "Administrator"],
  "Required at launch": ["Açılışta gerekli", "Requis au lancement", "Necesario al iniciar", "Beim Start erforderlich"],
  "Install": ["Kurulum", "Installation", "Instalación", "Installation"],
  "None, unzip anywhere": ["Yok, her yere aç", "Aucune, décompressez où vous voulez", "Ninguna, descomprime donde quieras", "Keine, überall entpacken"],
  "Data": ["Veri", "Données", "Datos", "Daten"],
  "License": ["Lisans", "Licence", "Licencia", "Lizenz"],
  "MIT, open source": ["MIT, açık kaynak", "MIT, open source", "MIT, código abierto", "MIT, Open Source"],
  "Copy": ["Kopyala", "Copier", "Copiar", "Kopieren"],
  "Copied": ["Kopyalandı", "Copié", "Copiado", "Kopiert"],
  "Select it": ["Seç", "Sélectionner", "Seleccionar", "Auswählen"],
  "Compare the hash before you run it. Older builds and their hashes are on the release page.": [
    "Çalıştırmadan önce hash'i karşılaştır. Eski derlemeler ve hash'leri sürüm sayfasında.",
    "Comparez le hash avant de l'exécuter. Les anciennes versions et leurs hash sont sur la page des versions.",
    "Compara el hash antes de ejecutarlo. Las versiones anteriores y sus hash están en la página de versiones.",
    "Vergleiche den Hash, bevor du sie startest. Ältere Builds und ihre Hashes stehen auf der Release-Seite."
  ],
  "Security": ["Güvenlik", "Sécurité", "Seguridad", "Sicherheit"],
  "Contributing": ["Katkı", "Contribuer", "Contribuir", "Mitwirken"],
  "Accessibility": ["Erişilebilirlik", "Accessibilité", "Accesibilidad", "Barrierefreiheit"],
  "Windows is a trademark of Microsoft. This project is not affiliated with Microsoft.": [
    "Windows, Microsoft'un ticari markasıdır. Bu proje Microsoft ile bağlantılı değildir.",
    "Windows est une marque de Microsoft. Ce projet n'est pas affilié à Microsoft.",
    "Windows es una marca de Microsoft. Este proyecto no está afiliado a Microsoft.",
    "Windows ist eine Marke von Microsoft. Dieses Projekt ist nicht mit Microsoft verbunden."
  ],
  "Pause motion": ["Hareketi duraklat", "Mettre l'animation en pause", "Pausar animación", "Bewegung pausieren"],
  "Play motion": ["Hareketi oynat", "Reprendre l'animation", "Reanudar animación", "Bewegung fortsetzen"],

  "Available from the Microsoft Store. This version installs and updates through Microsoft Store.": [
    "Microsoft Store'da edinilebilir. Bu sürüm Microsoft Store üzerinden kurulur ve güncellenir.",
    "Disponible sur le Microsoft Store. Cette version s'installe et se met à jour via le Microsoft Store.",
    "Disponible en Microsoft Store. Esta versión se instala y se actualiza a través de Microsoft Store.",
    "Im Microsoft Store verfügbar. Diese Version wird über den Microsoft Store installiert und aktualisiert."
  ],
  "At a glance": ["Bir bakışta", "En bref", "De un vistazo", "Auf einen Blick"],
  "App": ["Uygulama", "Application", "Aplicación", "App"],
  "Account": ["Hesap", "Compte", "Cuenta", "Konto"],
  "Not required": ["Gerekmez", "Non requis", "No requerido", "Nicht erforderlich"],
  "Telemetry": ["Telemetri", "Télémétrie", "Telemetría", "Telemetrie"],
  "Languages": ["Diller", "Langues", "Idiomas", "Sprachen"],
  "Your settings, your data.": [
    "Ayarların sende kalır.",
    "Vos paramètres, vos données.",
    "Tus ajustes, tus datos.",
    "Deine Einstellungen, deine Daten."
  ],
  "Everything the app stores stays on your PC, and the tweaks that weaken security are never selected for you.": [
    "Uygulamanın sakladığı her şey bilgisayarında kalır ve güvenliği zayıflatan tweak'ler senin için asla seçilmez.",
    "Tout ce que l'app enregistre reste sur votre PC, et les tweaks qui affaiblissent la sécurité ne sont jamais sélectionnés à votre place.",
    "Todo lo que guarda la app se queda en tu PC, y los tweaks que debilitan la seguridad nunca se seleccionan por ti.",
    "Alles, was die App speichert, bleibt auf deinem PC, und Tweaks, die die Sicherheit schwächen, werden nie für dich ausgewählt."
  ],
  "No telemetry, no account and no ads. Settings and journals stay on your PC.": [
    "Telemetri, hesap ve reklam yok. Ayarlar ve günlükler bilgisayarında kalır.",
    "Aucune télémétrie, aucun compte et aucune publicité. Les paramètres et journaux restent sur votre PC.",
    "Sin telemetría, sin cuenta y sin anuncios. Los ajustes y registros se quedan en tu PC.",
    "Keine Telemetrie, kein Konto und keine Werbung. Einstellungen und Journale bleiben auf deinem PC."
  ],
  "Tweaks that weaken security stay in Advanced, off by default, with a warning.": [
    "Güvenliği zayıflatan tweak'ler Gelişmiş bölümünde kalır, varsayılan olarak kapalıdır ve uyarı taşır.",
    "Les tweaks qui affaiblissent la sécurité restent dans Avancé, désactivés par défaut, avec un avertissement.",
    "Los tweaks que debilitan la seguridad permanecen en Avanzado, desactivados por defecto y con un aviso.",
    "Tweaks, die die Sicherheit schwächen, bleiben unter Erweitert, standardmäßig aus und mit einer Warnung."
  ],
  "Support": ["Destek", "Assistance", "Soporte", "Support"]
};

const HTML = {
  "hero.title": [
    "Geri alabileceğin bir <em>debloater</em>.",
    "Un debloater <em>réversible</em>.",
    "Un debloater <em>reversible</em>.",
    "Ein <em>umkehrbarer</em> Debloater."
  ],
  "trust.journal": [
    "Uygulanan her değişiklik <code>%LOCALAPPDATA%\\ErogzDebloater\\journals</code> altına yazılır.",
    "Chaque modification appliquée est écrite dans <code>%LOCALAPPDATA%\\ErogzDebloater\\journals</code>.",
    "Cada cambio aplicado se escribe en <code>%LOCALAPPDATA%\\ErogzDebloater\\journals</code>.",
    "Jede angewendete Änderung landet in <code>%LOCALAPPDATA%\\ErogzDebloater\\journals</code>."
  ],
  "faq.path": [
    "<code>%LOCALAPPDATA%\\ErogzDebloater</code> içinde, yan yana. Uygulama klasörünü yeni sürümle değiştirmek ikisini de korur. Klasörü silersen uygulama temiz başlar.",
    "Dans <code>%LOCALAPPDATA%\\ErogzDebloater</code>, côte à côte. Remplacer le dossier de l'app par une version plus récente conserve les deux. Supprimez le dossier et l'app repart propre.",
    "En <code>%LOCALAPPDATA%\\ErogzDebloater</code>, uno junto al otro. Reemplazar la carpeta de la app por una versión más nueva conserva ambos. Si borras la carpeta, la app empieza limpia.",
    "In <code>%LOCALAPPDATA%\\ErogzDebloater</code>, nebeneinander. Ein neuerer Build im App-Ordner behält beides. Ordner löschen, und die App startet sauber."
  ]
};

const STORE_META = {
  en: {
    title: "Erogz Debloater: Windows 11 debloater from Microsoft Store",
    description: "Erogz Debloater for Windows 11, available from Microsoft Store. A reversible debloater with a dry-run plan, a restore point and an undo journal.",
    og: "Erogz Debloater for Windows 11, available from Microsoft Store. A reversible debloater with a dry-run plan, a restore point and an undo journal.",
    locale: "en_US"
  },
  tr: {
    title: "Erogz Debloater: Microsoft Store'dan Windows 11 debloater",
    description: "Microsoft Store'da sunulan Windows 11 için Erogz Debloater. Deneme planı, geri yükleme noktası ve geri alma günlüğü olan geri alınabilir bir debloater.",
    og: "Microsoft Store'da sunulan Windows 11 için Erogz Debloater. Deneme planı, geri yükleme noktası ve geri alma günlüğü olan geri alınabilir bir debloater.",
    locale: "tr_TR"
  },
  fr: {
    title: "Erogz Debloater : debloater Windows 11 sur le Microsoft Store",
    description: "Erogz Debloater pour Windows 11, disponible sur le Microsoft Store. Un debloater réversible avec plan à blanc, point de restauration et journal de retour arrière.",
    og: "Erogz Debloater pour Windows 11, disponible sur le Microsoft Store. Un debloater réversible avec plan à blanc, point de restauration et journal de retour arrière.",
    locale: "fr_FR"
  },
  es: {
    title: "Erogz Debloater: debloater de Windows 11 en Microsoft Store",
    description: "Erogz Debloater para Windows 11, disponible en Microsoft Store. Un debloater reversible con plan de prueba, punto de restauración y registro de deshacer.",
    og: "Erogz Debloater para Windows 11, disponible en Microsoft Store. Un debloater reversible con plan de prueba, punto de restauración y registro de deshacer.",
    locale: "es_ES"
  },
  de: {
    title: "Erogz Debloater: Windows 11 Debloater im Microsoft Store",
    description: "Erogz Debloater für Windows 11, verfügbar im Microsoft Store. Ein umkehrbarer Debloater mit Testplan, Wiederherstellungspunkt und Rückgängig-Journal.",
    og: "Erogz Debloater für Windows 11, verfügbar im Microsoft Store. Ein umkehrbarer Debloater mit Testplan, Wiederherstellungspunkt und Rückgängig-Journal.",
    locale: "de_DE"
  }
};

const META = {
  en: {
    title: "Erogz Debloater: a Windows 11 debloater you can undo",
    description: "Portable Windows 11 debloater with a dry-run plan, a restore point and an undo journal. 90 reversible tweaks, 5 languages, no installer.",
    og: "90 reversible Windows 11 tweaks, a dry-run plan and an undo journal. Portable, open source, no installer.",
    locale: "en_US"
  },
  tr: {
    title: "Erogz Debloater: geri alınabilir Windows 11 debloater",
    description: "Taşınabilir Windows 11 debloater: deneme planı, geri yükleme noktası ve geri alma günlüğü. 90 geri alınabilir tweak, 5 dil, kurulum yok.",
    og: "90 geri alınabilir Windows 11 tweak, deneme planı ve geri alma günlüğü. Taşınabilir, açık kaynak, kurulum yok.",
    locale: "tr_TR"
  },
  fr: {
    title: "Erogz Debloater : un debloater Windows 11 réversible",
    description: "Debloater Windows 11 portable avec plan à blanc, point de restauration et journal de retour arrière. 90 tweaks réversibles, 5 langues, sans installateur.",
    og: "90 tweaks Windows 11 réversibles, un plan à blanc et un journal de retour arrière. Portable, open source, sans installateur.",
    locale: "fr_FR"
  },
  es: {
    title: "Erogz Debloater: un debloater de Windows 11 reversible",
    description: "Debloater portátil para Windows 11 con plan de prueba, punto de restauración y registro de deshacer. 90 tweaks reversibles, 5 idiomas, sin instalador.",
    og: "90 tweaks reversibles para Windows 11, plan de prueba y registro de deshacer. Portátil, código abierto, sin instalador.",
    locale: "es_ES"
  },
  de: {
    title: "Erogz Debloater: ein umkehrbarer Windows 11 Debloater",
    description: "Portabler Windows 11 Debloater mit Testplan, Wiederherstellungspunkt und Rückgängig-Journal. 90 umkehrbare Tweaks, 5 Sprachen, kein Installer.",
    og: "90 umkehrbare Windows 11 Tweaks, ein Testplan und ein Rückgängig-Journal. Portabel, Open Source, kein Installer.",
    locale: "de_DE"
  }
};

window.ErogzI18n = {
  languages: LANGS,
  order: ORDER,
  text: TEXT,
  html: HTML,
  meta: META,
  storeMeta: STORE_META
};
