namespace BizLayer.Domain
{
    public class FeaturesInfo
    {
        public long FeatureId { get; set; }
        public string? FeatureName { get; set; }
        public string? FeatureGroupName { get; set; }
        public string? MenuName { get; set; }
        public long MenuId { get; set; }
        public bool IsActive { get; set; }
        public bool IsChecked { get; set; }
        public long RoleID { get; set; }
    }
}
