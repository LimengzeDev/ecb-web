using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200026E RID: 622
	public class HideObjRecord : StandardRecord
	{
		// Token: 0x06001729 RID: 5929 RVA: 0x00052657 File Offset: 0x00050857
		public HideObjRecord()
		{
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x0005265F File Offset: 0x0005085F
		public HideObjRecord(RecordInputStream in1)
		{
			this.field_1_hide_obj = in1.ReadShort();
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x00052673 File Offset: 0x00050873
		public void SetHideObj(short hide)
		{
			this.field_1_hide_obj = hide;
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x0005267C File Offset: 0x0005087C
		public short GetHideObj()
		{
			return this.field_1_hide_obj;
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x00052684 File Offset: 0x00050884
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[HIDEOBJ]\n");
			stringBuilder.Append("    .hideobj         = ").Append(StringUtil.ToHexString(this.GetHideObj())).Append("\n");
			stringBuilder.Append("[/HIDEOBJ]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x000526DB File Offset: 0x000508DB
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.GetHideObj());
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x000526E9 File Offset: 0x000508E9
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x000526EC File Offset: 0x000508EC
		public override short Sid
		{
			get
			{
				return 141;
			}
		}

		// Token: 0x04000D96 RID: 3478
		public const short sid = 141;

		// Token: 0x04000D97 RID: 3479
		public const short HIDE_ALL = 2;

		// Token: 0x04000D98 RID: 3480
		public const short SHOW_PLACEHOLDERS = 1;

		// Token: 0x04000D99 RID: 3481
		public const short SHOW_ALL = 0;

		// Token: 0x04000D9A RID: 3482
		private short field_1_hide_obj;
	}
}
