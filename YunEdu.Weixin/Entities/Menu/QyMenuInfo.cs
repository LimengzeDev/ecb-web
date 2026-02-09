using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace YunEdu.Weixin.Entities.Menu
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class QyMenuInfo
	{
		// Token: 0x060000FF RID: 255 RVA: 0x0000576C File Offset: 0x0000396C
		public QyMenuInfo(string name, MenuButtonType buttonType, string value)
		{
			this.name = name;
			this.type = buttonType.ToString();
			if (buttonType == MenuButtonType.click)
			{
				this.key = value;
				return;
			}
			if (buttonType == MenuButtonType.view)
			{
				this.url = value;
				return;
			}
			if (buttonType == MenuButtonType.scancode_push)
			{
				this.key = value;
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000057B9 File Offset: 0x000039B9
		public QyMenuInfo(string name, IEnumerable<QyMenuInfo> sub_button)
		{
			this.name = name;
			this.sub_button = new List<QyMenuInfo>();
			this.sub_button.AddRange(sub_button);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000057DF File Offset: 0x000039DF
		public QyMenuInfo()
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000057E7 File Offset: 0x000039E7
		// (set) Token: 0x06000103 RID: 259 RVA: 0x000057EF File Offset: 0x000039EF
		public string name { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000104 RID: 260 RVA: 0x000057F8 File Offset: 0x000039F8
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00005800 File Offset: 0x00003A00
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string type { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005809 File Offset: 0x00003A09
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00005811 File Offset: 0x00003A11
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string key { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000581A File Offset: 0x00003A1A
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00005822 File Offset: 0x00003A22
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string url { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000582B File Offset: 0x00003A2B
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00005833 File Offset: 0x00003A33
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<QyMenuInfo> sub_button { get; set; }
	}
}
