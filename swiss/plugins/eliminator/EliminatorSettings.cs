using lib.io;

namespace plugins.eliminator
{
    public class EliminatorSettings
    {
        // --- ARGOMENTI FISSI ---
        [Fixed(0, "percorso", "Il percorso target da cui avviare la cancellazione (usa '.' per la cartella corrente)")]
        public string TargetPath { get; set; } = string.Empty;

        // --- opzioni del comando ---

        [Option(CliMeta.WhatIfFlag, CliMeta.WhatIfDescription, "Configurazione")]
        public bool WhatIf { get; set; }

        [Option("recursive|r", "Scansiona anche le sottocartelle", "Configurazione")]
        public bool Recursive { get; set; }

        [Option("drop-source|ds", "In modalità dirs-only cancella al termine anche la cartella target", "Configurazione")]
        public bool DropSource { get; set; } = false;

        [Option("dirs-only|do", "Salta i file ed elimina solo le cartelle vuote, supportando i filtri", "Configurazione")]
        public bool DirsOnly { get; set; } = false;

        [Option(CliMeta.SilenceFlag, CliMeta.SilenceDesc, "Configurazione")]
        public bool Silence { get; set; } = false;

        [Option("threads|t", "Specifica il numero massimo di thread (default: numero di core della CPU)", "Configurazione")]
        public int? Threads { get; set; }

        [Option("force", "Forza l'operazione senza chiedere conferma", "Configurazione")]
        public bool Force { get; set; } = false;

        // -- opzioni di gestione degli errori

        [Option("ignore-errors|ie", "Se attivo tollera i fallimenti d'I/O e continua l'esecuzione", "Gestione errori")]
        public bool IgnoreErrors { get; set; } = false;

        [Option("log-errors|le", "Se attivo Traccia gli errori dettagliati in un file di log", "Gestione errori")]
        public bool LogErrors { get; set; } = false;

        // --- opzioni di filtraggio ---

        [Option(CliMeta.FilePatternFlag, CliMeta.FilePatternDesc, "Filtri")]
        public string? Pattern { get; set; }

        [Option(CliMeta.PatternMatchTypeFlag, CliMeta.PatternMatchTypeDescription, "Filtri")]
        public PatternMatchType PatternMatchType { get; set; } = PatternMatchType.Auto;

        [Option("ignore-case|i", "Rende la ricerca case-insensitive", "Filtri")]
        public bool IgnoreCase { get; set; }

        [Option(CliMeta.HiddenFlag, CliMeta.HiddenDesc, "Filtri")]
        public bool IncludeHidden { get; set; } = false;
        

        [Option(CliMeta.DateAfterFlag, CliMeta.DateAfterDesc, "Filtri")]
        public RelativeDateTime? DateAfter { get; set; }

        [Option(CliMeta.DateBeforeFlag, CliMeta.DateBeforeDesc, "Filtri")]
        public RelativeDateTime? DateBefore { get; set; }

        [Option(CliMeta.MinSizeFlag, CliMeta.MinSizeDesc, "Filtri")]
        public RelativeSize? MinSize { get; set; }
        
        [Option(CliMeta.MaxSizeFlag, CliMeta.MaxSizeDesc, "Filtri")]
        public RelativeSize? MaxSize { get; set; }
    }
}