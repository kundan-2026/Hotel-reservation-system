using UiPath.CodedWorkflows.DescriptorIntegration;

namespace Mail_Check_and_Move_RoboticEnterpriseFramework.ObjectRepository
{
    public static class Descriptors
    {
    }
}

namespace Mail_Check_and_Move_RoboticEnterpriseFramework._Implementation
{
    internal class ScreenDescriptorDefinition : IScreenDescriptorDefinition
    {
        public IScreenDescriptor Screen { get; set; }
        public string Reference { get; set; }
        public string DisplayName { get; set; }
    }

    internal class ElementDescriptorDefinition : IElementDescriptorDefinition
    {
        public IScreenDescriptor Screen { get; set; }
        public string Reference { get; set; }
        public string DisplayName { get; set; }
        public IElementDescriptor ParentElement { get; set; }
        public IElementDescriptor Element { get; set; }
    }
}