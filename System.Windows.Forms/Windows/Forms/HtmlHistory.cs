using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000271 RID: 625
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class HtmlHistory : IDisposable
	{
		// Token: 0x060025C1 RID: 9665 RVA: 0x000B4A7E File Offset: 0x000B2C7E
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		internal HtmlHistory(UnsafeNativeMethods.IOmHistory history)
		{
			this.htmlHistory = history;
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x000B4A8D File Offset: 0x000B2C8D
		private UnsafeNativeMethods.IOmHistory NativeOmHistory
		{
			get
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().Name);
				}
				return this.htmlHistory;
			}
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x000B4AAE File Offset: 0x000B2CAE
		public void Dispose()
		{
			this.htmlHistory = null;
			this.disposed = true;
			GC.SuppressFinalize(this);
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x000B4AC4 File Offset: 0x000B2CC4
		public int Length
		{
			get
			{
				return (int)this.NativeOmHistory.GetLength();
			}
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000B4AD4 File Offset: 0x000B2CD4
		public void Back(int numberBack)
		{
			if (numberBack < 0)
			{
				throw new ArgumentOutOfRangeException("numberBack", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"numberBack",
					numberBack.ToString(CultureInfo.CurrentCulture),
					0.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (numberBack > 0)
			{
				object obj = -numberBack;
				this.NativeOmHistory.Go(ref obj);
			}
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000B4B44 File Offset: 0x000B2D44
		public void Forward(int numberForward)
		{
			if (numberForward < 0)
			{
				throw new ArgumentOutOfRangeException("numberForward", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"numberForward",
					numberForward.ToString(CultureInfo.CurrentCulture),
					0.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (numberForward > 0)
			{
				object obj = numberForward;
				this.NativeOmHistory.Go(ref obj);
			}
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x000B4BB0 File Offset: 0x000B2DB0
		public void Go(Uri url)
		{
			this.Go(url.ToString());
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000B4BC0 File Offset: 0x000B2DC0
		public void Go(string urlString)
		{
			object obj = urlString;
			this.NativeOmHistory.Go(ref obj);
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x000B4BDC File Offset: 0x000B2DDC
		public void Go(int relativePosition)
		{
			object obj = relativePosition;
			this.NativeOmHistory.Go(ref obj);
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060025CA RID: 9674 RVA: 0x000B4BFD File Offset: 0x000B2DFD
		public object DomHistory
		{
			get
			{
				return this.NativeOmHistory;
			}
		}

		// Token: 0x0400101E RID: 4126
		private UnsafeNativeMethods.IOmHistory htmlHistory;

		// Token: 0x0400101F RID: 4127
		private bool disposed;
	}
}
