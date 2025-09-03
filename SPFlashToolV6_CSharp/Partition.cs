namespace SPFlashToolV6_CSharp
{
    public class Partition
    {
        public string Name { get; set; }
        public long StartAddress { get; set; }
        public long Size { get; set; }
        public string FileName { get; set; }
        public bool IsDownload { get; set; }
        public string Region { get; set; }
        public string Storage { get; set; }
        public string OperationType { get; set; }
    }
}
