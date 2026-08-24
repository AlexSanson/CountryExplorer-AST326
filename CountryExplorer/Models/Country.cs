using SQLite;

namespace CountryExplorer.Models
{
    [Table("Countries")]
    public class Country
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public string OfficialName { get; set; }
        public string Capital { get; set; }
        public string Region { get; set; }
        public string Population { get; set; }
        public string FlagUrl { get; set; }
        public string Currencies { get; set; }
        public string Languages { get; set; }
    }
}
