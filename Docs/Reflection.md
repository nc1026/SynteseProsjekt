Refleksjonsnotat

Jeg planla oppgave ved å identifisere hvilken struktur og navngiving av klasser jeg synes var logisk.
Så delte jeg funksjonalitet opp i sine respektive klasser.
LogService tar seg av all tilgang og manipulasjon av liste over logs.
FileHandler tar seg av all filbehandlig.
PrintHelper er en hjelper for å vise menyene i Console.

LogService har fått noen flere metoder og noen metoder har endret signatur, bortsett fra det tror jeg jeg i grove trekk fulgte
strukturen slik jeg satt den opp i UML-en på forhånd.

Jeg ville lagt LogsPath og ReportsPath i en appsettings.json og gjort dem tilgjengelig for at bruker kan sette dem selv.

KI: Ikke brukt