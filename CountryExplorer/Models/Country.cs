using SQLite;

namespace CountryExplorer.Models
{
    [Table("Countries")]
    public class Country
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string OfficialName { get; set; } = string.Empty;
        public string Capital { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Population { get; set; } = string.Empty;
        public string FlagUrl { get; set; } = string.Empty;
        public string Currencies { get; set; } = string.Empty;
        public string Languages { get; set; } = string.Empty;
    }
}
