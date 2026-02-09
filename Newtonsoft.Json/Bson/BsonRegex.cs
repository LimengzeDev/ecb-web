using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200000E RID: 14
	internal class BsonRegex : BsonToken
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000043EC File Offset: 0x000025EC
		// (set) Token: 0x06000083 RID: 131 RVA: 0x000043F4 File Offset: 0x000025F4
		public BsonString Pattern { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000043FD File Offset: 0x000025FD
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004405 File Offset: 0x00002605
		public BsonString Options { get; set; }

		// Token: 0x06000086 RID: 134 RVA: 0x0000440E File Offset: 0x0000260E
		public BsonRegex(string pattern, string options)
		{
			this.Pattern = new BsonString(pattern, false);
			this.Options = new BsonString(options, false);
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00004430 File Offset: 0x00002630
		public override BsonType Type
		{
			get
			{
				return BsonType.Regex;
			}
		}
	}
}
