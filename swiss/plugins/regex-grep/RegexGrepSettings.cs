using lib.io;

namespace plugins.regexgrep
{
    public class RegexGrepSettings
    {
        // --- ARGOMENTI FISSI ---

        [Fixed(0, "pattern", "Il pattern regex da ricercare")]
        public string Pattern { get; set; } = string.Empty;

        // --- OPZIONI ---

        // CONFIGURAZIONE

        [Option(CliMeta.PathFlag, CliMeta.PathDesc, "Configurazione")]
        public string? TargetPath { get; set; } = null;

        [Option(CliMeta.SilenceFlag, CliMeta.SilenceDesc, "Configurazione")]
        public bool Silence { get; set; } = false;

        [Option("ignore-case|i", "Regex case insensitive", "Configurazione")]
        public bool IgnoreCase { get; set; }

        [Option("recurse|r", "Se attivo ricerca anche nelle sottocartelle", "Configurazione")]
        public bool RecurseSubdirectories { get; set; } = false;
        [Option(CliMeta.HiddenFlag, CliMeta.HiddenDesc, "Configurazione")]
        public bool IncludeHidden { get; set; } = false;

        [Option("fixed|f", "Disabilita la regex, cerca direttamente la stringa", "Configurazione")]
        public bool FixedPattern { get; set; }

        [Option("count|c", "Restituisce il numero di match per ogni file", "Configurazione")]
        public bool Count { get; set; }

        [Option("count-min|min", "Se --count attivo, mostra i risultati solo se trova almeno n (valore in input) match", "Configurazione")]
        public int MinCount { get; set; } = 1;

        [Option("count-max|max", "Se --count attivo, mostra i risultati solo se trova al massimo n (valore in input) match", "Configurazione")]
        public int MaxCount { get; set; } = -1;

        [Option(CliMeta.ThreadsFlag, CliMeta.ThreadsDesc, "Configurazione")]
        public int Threads { get; set; } = Environment.ProcessorCount;

        [Option(CliMeta.MinimalOutputFlag, CliMeta.MinimalOutputDesc, "Configurazione")]
        public bool MinimalOutput { get; set; } = false;

        // FILTRI

        [Option("dir-exclude|ex", "Aggiunge cartelle da escludere (separate da virgola)", "Filtri")]
        public string? ExcludeDirs { get; set; }

        [Option("dir-include|in", "Riabilita cartelle escluse di default (separate da virgola)", "Filtri")]
        public string? IncludeDirs { get; set; }

        [Option(CliMeta.FilePatternFlag, CliMeta.FilePatternDesc, "Filtri")]
        public string? PatternFileFilter { get; set; }

        [Option(CliMeta.PatternMatchTypeFlag, CliMeta.PatternMatchTypeDescription, "Filtri")]
        public PatternMatchType PatternMatchType { get; set; } = PatternMatchType.Auto;

        [Option(CliMeta.DateAfterFlag, CliMeta.DateAfterDesc, "Filtri")]
        public RelativeDateTime? DateAfter { get; set; }

        [Option(CliMeta.DateBeforeFlag, CliMeta.DateBeforeDesc, "Filtri")]
        public RelativeDateTime? DateBefore { get; set; }

        // output

        [Option(CliMeta.FormatFlag, CliMeta.FormatDesc, "Output")]
        public string? Format { get; set; }

        [Option(CliMeta.OutputFileFlag, CliMeta.OutputFileDesc, "Output")]
        public string? OutputFile { get; set; }
    }
}