using lib.io;

namespace plugins.count
{
    public class CountSettings
    {
        // --- ARGOMENTI FISSI ---

        // --- CONFIGURAZIONE ---

        [Option(CliMeta.PathFlag, CliMeta.PathDesc, "Configurazione")]
        public string? TargetPath { get; set; } = null;

        [Option("dirs|d", "Conta le cartelle anziché i file", "Configurazione")]
        public bool Dirs { get; set; }

        [Option(CliMeta.HiddenFlag, CliMeta.HiddenDesc, "Configurazione")]
        public bool IncludeHidden { get; set; } = false;

        [Option("recursive|r", "Scansiona e conta anche nelle sottocartelle", "Configurazione")]
        public bool Recursive { get; set; }

        [Option("ignore-case|i", "Rende la ricerca del pattern case-insensitive", "Configurazione")]
        public bool IgnoreCase { get; set; }

        [Option(CliMeta.MinimalOutputFlag, CliMeta.MinimalOutputDesc, "Configurazione")]
        public bool MinimalOutput { get; set; } = false;

        // --- FILTRI ---

        [Option(CliMeta.PatternMatchTypeFlag, CliMeta.PatternMatchTypeDescription, "Filtri")]
        public PatternMatchType PatternMatchType { get; set; } = PatternMatchType.Auto;

        [Option(CliMeta.FilePatternFlag, CliMeta.FilePatternDesc, "Filtri")]
        public string? Pattern { get; set; }

        [Option(CliMeta.DateAfterFlag, CliMeta.DateAfterDesc, "Filtri")]
        public RelativeDateTime? DateAfter { get; set; }

        [Option(CliMeta.DateBeforeFlag, CliMeta.DateBeforeDesc, "Filtri")]
        public RelativeDateTime? DateBefore { get; set; }

        [Option(CliMeta.MinSizeFlag, CliMeta.MinSizeDesc, "Filtri")]
        public RelativeSize? MinSize { get; set; }

        [Option(CliMeta.MaxSizeFlag, CliMeta.MaxSizeDesc, "Filtri")]
        public RelativeSize? MaxSize { get; set; }

        [Option(CliMeta.DirsExcludePatternFlag, CliMeta.DirsExcludePatternDesc, "Filtri")]
        public string? ExcludeDirsPattern { get; set; } = null;
    }
}