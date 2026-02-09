using System;
using System.Drawing;
using System.Globalization;

namespace System.Windows.Forms.Internal
{
	// Token: 0x02000500 RID: 1280
	internal sealed class WindowsSolidBrush : WindowsBrush
	{
		// Token: 0x06005421 RID: 21537 RVA: 0x0015F44C File Offset: 0x0015D64C
		protected override void CreateBrush()
		{
			IntPtr intPtr = IntSafeNativeMethods.CreateSolidBrush(ColorTranslator.ToWin32(base.Color));
			intPtr == IntPtr.Zero;
			base.NativeHandle = intPtr;
		}

		// Token: 0x06005422 RID: 21538 RVA: 0x0015F47D File Offset: 0x0015D67D
		public WindowsSolidBrush(DeviceContext dc) : base(dc)
		{
		}

		// Token: 0x06005423 RID: 21539 RVA: 0x0015F486 File Offset: 0x0015D686
		public WindowsSolidBrush(DeviceContext dc, Color color) : base(dc, color)
		{
		}

		// Token: 0x06005424 RID: 21540 RVA: 0x0015F490 File Offset: 0x0015D690
		public override object Clone()
		{
			return new WindowsSolidBrush(base.DC, base.Color);
		}

		// Token: 0x06005425 RID: 21541 RVA: 0x0015F4A3 File Offset: 0x0015D6A3
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: Color={1}", new object[]
			{
				base.GetType().Name,
				base.Color
			});
		}
	}
}
