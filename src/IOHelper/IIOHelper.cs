namespace IOHelper
{
    public interface IIOHelper
    {
        string ReadValue(string section, string key, string defaultValue);
        void WriteValue(string section, string key, string value);
    }
}
