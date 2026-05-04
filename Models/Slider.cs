using WebApplication7.Models.Base;

namespace WebApplication7.Models
{
    public class Slider: BaseEntity
    {
        public string ImageUrl { get; set; }
        public string Desc { get; set; }
        public string Position { get; set; }
        public string Name { get; set; }

    }
}
