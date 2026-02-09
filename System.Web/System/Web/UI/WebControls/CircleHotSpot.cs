using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000394 RID: 916
	public sealed class CircleHotSpot : HotSpot
	{
		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06002BB4 RID: 11188 RVA: 0x0008EC36 File Offset: 0x0008CE36
		protected internal override string MarkupName
		{
			get
			{
				return "circle";
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06002BB5 RID: 11189 RVA: 0x0008EC40 File Offset: 0x0008CE40
		// (set) Token: 0x06002BB6 RID: 11190 RVA: 0x0008EC69 File Offset: 0x0008CE69
		[DefaultValue(0)]
		[WebCategory("Appearance")]
		[WebSysDescription("CircleHotSpot_Radius")]
		public int Radius
		{
			get
			{
				object obj = base.ViewState["Radius"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["Radius"] = value;
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06002BB7 RID: 11191 RVA: 0x0008EC90 File Offset: 0x0008CE90
		// (set) Token: 0x06002BB8 RID: 11192 RVA: 0x0008ECB9 File Offset: 0x0008CEB9
		[DefaultValue(0)]
		[WebCategory("Appearance")]
		[WebSysDescription("CircleHotSpot_X")]
		public int X
		{
			get
			{
				object obj = base.ViewState["X"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["X"] = value;
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x0008ECD4 File Offset: 0x0008CED4
		// (set) Token: 0x06002BBA RID: 11194 RVA: 0x0008ECFD File Offset: 0x0008CEFD
		[DefaultValue(0)]
		[WebCategory("Appearance")]
		[WebSysDescription("CircleHotSpot_Y")]
		public int Y
		{
			get
			{
				object obj = base.ViewState["Y"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Y"] = value;
			}
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x0008ED18 File Offset: 0x0008CF18
		public override string GetCoordinates()
		{
			return string.Concat(new object[]
			{
				this.X,
				",",
				this.Y,
				",",
				this.Radius
			});
		}
	}
}
