namespace PropertyApp.Model
{
    public class PropertyRepo
    {
        public static List<Property> AllProperties => new List<Property>
        {
            new Property
            {
                Address = "38291 Meadowbrook Rd, Salt Lake City, UT",
                Price = "$475,000",
                DefaultImage = "house1.jpg",
                Images = new List<string>
                {
                    "house1.jpg",
                    "house1.jpg",
                    "house1.jpg"
                }
            },
            new Property
            {
                Address = "1420 Canyon Crest Dr, Park City, UT",
                Price = "$850,000",
                DefaultImage = "house2.jpg",
                Images = new List<string>
                {
                    "house2.jpg",
                    "house2.jpg",
                    "house2.jpg"
                }
            },
            new Property
            {
                Address = "742 Evergreen Terrace, Tooele, UT",
                Price = "$389,000",
                DefaultImage = "house3.jpg",
                Images = new List<string>
                {
                    "house3.jpg",
                    "house3.jpg",
                    "house3.jpg"
                }
            },
            new Property
            {
                Address = "9051 Silver Maple Ln, Draper, UT",
                Price = "$620,000",
                DefaultImage = "house4.jpg",
                Images = new List<string>
                {
                    "house4.jpg",
                    "house4.jpg",
                    "house4.jpg"
                }
            }
        };
    }
}
