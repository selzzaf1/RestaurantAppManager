namespace Entities.TableModels
{
    public class HomeViewModel
    {
        public List<About> Abouts { get; set; } = new List<About>();
        public List<Food> Foods { get; set; } = new List<Food>();
        public List<Position> Positions { get; set; } = new List<Position>();
        public List<Team> Teams { get; set; } = new List<Team>();
        public List<Testimonial> Testimonials { get; set; } = new List<Testimonial>();
    }
}
