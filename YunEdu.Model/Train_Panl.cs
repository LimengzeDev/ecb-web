using System;

namespace YunEdu.Model
{
	// Token: 0x0200008E RID: 142
	[Serializable]
	public class Train_Panl
	{
		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0000A852 File Offset: 0x00009852
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x0000A849 File Offset: 0x00009849
		public int PanlID
		{
			get
			{
				return this._panlid;
			}
			set
			{
				this._panlid = value;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0000A863 File Offset: 0x00009863
		// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x0000A85A File Offset: 0x0000985A
		public string PanlTitle
		{
			get
			{
				return this._panltitle;
			}
			set
			{
				this._panltitle = value;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0000A874 File Offset: 0x00009874
		// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x0000A86B File Offset: 0x0000986B
		public string PanlSummary
		{
			get
			{
				return this._panlsummary;
			}
			set
			{
				this._panlsummary = value;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0000A885 File Offset: 0x00009885
		// (set) Token: 0x06000FFA RID: 4090 RVA: 0x0000A87C File Offset: 0x0000987C
		public int PanlScore
		{
			get
			{
				return this._panlscore;
			}
			set
			{
				this._panlscore = value;
			}
		}

		// Token: 0x040007C8 RID: 1992
		private int _panlid;

		// Token: 0x040007C9 RID: 1993
		private string _panltitle;

		// Token: 0x040007CA RID: 1994
		private string _panlsummary;

		// Token: 0x040007CB RID: 1995
		private int _panlscore;
	}
}
