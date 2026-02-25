namespace sapper
{
	internal class Cell
	{
		public bool IsMine { get; set; }
		public bool IsFlag { get; set; }
		public bool IsOpen { get; set; }
		public int CountAround { get; set; }
	}
}
