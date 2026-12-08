namespace PropertyApp.Model
{
    public class Property
    {
        public string Id { get; set; }
        public string DefaultImage { get; set; }
        public string Address { get; set; }
        public string Price { get; set; }
        public List<string> Images { get; set; }
    }
}
