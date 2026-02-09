using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000130 RID: 304
	public class EscherOptRecord : AbstractEscherOptRecord
	{
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00020723 File Offset: 0x0001E923
		public override short Instance
		{
			get
			{
				this.Instance = (short)this.properties.Count;
				return base.Instance;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x0002073D File Offset: 0x0001E93D
		internal override short Options
		{
			get
			{
				short instance = this.Instance;
				short version = this.Version;
				return base.Options;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00020753 File Offset: 0x0001E953
		public override string RecordName
		{
			get
			{
				return "Opt";
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x0002075A File Offset: 0x0001E95A
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x00020769 File Offset: 0x0001E969
		public override short Version
		{
			get
			{
				this.Version = 3;
				return base.Version;
			}
			set
			{
				if (value != 3)
				{
					throw new ArgumentException("msofbtOPT can have only '0x3' version");
				}
				base.Version = value;
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00020784 File Offset: 0x0001E984
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance)));
			foreach (EscherProperty escherProperty in base.EscherProperties)
			{
				stringBuilder.Append(escherProperty.ToXml(tab + "\t"));
			}
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000536 RID: 1334
		public const short RECORD_ID = -4085;

		// Token: 0x04000537 RID: 1335
		public const string RECORD_DESCRIPTION = "msofbtOPT";
	}
}
