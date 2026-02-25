namespace TemperatureControlSystem.Models
{
    public class RefrigeratorInfoModel
    {
        public int RefrigeratorId { get; set; }
        public string RefrigeratorName { get; set; }
        public string LocationName { get; set; }
        public string MeasurementInfo { get; set; }
        public string StatusText { get; set; }
        public string StatusColor { get; set; }      // Для обводки
        public string StatusColorLight { get; set; } // Для фона
        public string StatusColorDark { get; set; }  // Для текста
    }
}
