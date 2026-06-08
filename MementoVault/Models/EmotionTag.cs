namespace MementoVault.Models
{
    public class EmotionTag
    {
        public int Id { get; set; }
        public string TagName { get; set; } = string.Empty;

        // İlişki: Bir etiketin birden fazla anısı olabilir
        public List<MemoryItem> MemoryItems { get; set; } = new List<MemoryItem>();
    }
}