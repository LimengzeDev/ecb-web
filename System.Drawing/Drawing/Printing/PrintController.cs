using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Drawing.Printing
{
	// Token: 0x02000060 RID: 96
	public abstract class PrintController
	{
		// Token: 0x0600076E RID: 1902 RVA: 0x0001E37A File Offset: 0x0001C57A
		protected PrintController()
		{
			IntSecurity.SafePrinting.Demand();
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x0001E38C File Offset: 0x0001C58C
		public virtual bool IsPreview
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0001E390 File Offset: 0x0001C590
		internal void Print(PrintDocument document)
		{
			IntSecurity.SafePrinting.Demand();
			PrintAction action;
			if (this.IsPreview)
			{
				action = PrintAction.PrintToPreview;
			}
			else
			{
				action = (document.PrinterSettings.PrintToFile ? PrintAction.PrintToFile : PrintAction.PrintToPrinter);
			}
			PrintEventArgs printEventArgs = new PrintEventArgs(action);
			document._OnBeginPrint(printEventArgs);
			if (printEventArgs.Cancel)
			{
				document._OnEndPrint(printEventArgs);
				return;
			}
			this.OnStartPrint(document, printEventArgs);
			if (printEventArgs.Cancel)
			{
				document._OnEndPrint(printEventArgs);
				this.OnEndPrint(document, printEventArgs);
				return;
			}
			bool flag = true;
			try
			{
				flag = (LocalAppContextSwitches.OptimizePrintPreview ? this.PrintLoopOptimized(document) : this.PrintLoop(document));
			}
			finally
			{
				try
				{
					try
					{
						document._OnEndPrint(printEventArgs);
						printEventArgs.Cancel = (flag | printEventArgs.Cancel);
					}
					finally
					{
						this.OnEndPrint(document, printEventArgs);
					}
				}
				finally
				{
					if (!IntSecurity.HasPermission(IntSecurity.AllPrinting))
					{
						IntSecurity.AllPrinting.Assert();
						document.PrinterSettings.PrintDialogDisplayed = false;
					}
				}
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0001E48C File Offset: 0x0001C68C
		private bool PrintLoop(PrintDocument document)
		{
			QueryPageSettingsEventArgs queryPageSettingsEventArgs = new QueryPageSettingsEventArgs((PageSettings)document.DefaultPageSettings.Clone());
			for (;;)
			{
				document._OnQueryPageSettings(queryPageSettingsEventArgs);
				if (queryPageSettingsEventArgs.Cancel)
				{
					break;
				}
				PrintPageEventArgs printPageEventArgs = this.CreatePrintPageEvent(queryPageSettingsEventArgs.PageSettings);
				Graphics graphics = this.OnStartPage(document, printPageEventArgs);
				printPageEventArgs.SetGraphics(graphics);
				try
				{
					document._OnPrintPage(printPageEventArgs);
					this.OnEndPage(document, printPageEventArgs);
				}
				finally
				{
					printPageEventArgs.Dispose();
				}
				if (printPageEventArgs.Cancel)
				{
					return true;
				}
				if (!printPageEventArgs.HasMorePages)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001E518 File Offset: 0x0001C718
		private bool PrintLoopOptimized(PrintDocument document)
		{
			PrintPageEventArgs printPageEventArgs = null;
			PageSettings pageSettings = (PageSettings)document.DefaultPageSettings.Clone();
			QueryPageSettingsEventArgs queryPageSettingsEventArgs = new QueryPageSettingsEventArgs(pageSettings);
			for (;;)
			{
				queryPageSettingsEventArgs.PageSettingsChanged = false;
				document._OnQueryPageSettings(queryPageSettingsEventArgs);
				if (queryPageSettingsEventArgs.Cancel)
				{
					break;
				}
				if (!queryPageSettingsEventArgs.PageSettingsChanged)
				{
					if (printPageEventArgs == null)
					{
						printPageEventArgs = this.CreatePrintPageEvent(queryPageSettingsEventArgs.PageSettings);
					}
					else
					{
						printPageEventArgs.CopySettingsToDevMode = false;
					}
					Graphics graphics = this.OnStartPage(document, printPageEventArgs);
					printPageEventArgs.SetGraphics(graphics);
				}
				else
				{
					printPageEventArgs = this.CreatePrintPageEvent(queryPageSettingsEventArgs.PageSettings);
					Graphics graphics2 = this.OnStartPage(document, printPageEventArgs);
					printPageEventArgs.SetGraphics(graphics2);
				}
				try
				{
					document._OnPrintPage(printPageEventArgs);
					this.OnEndPage(document, printPageEventArgs);
				}
				finally
				{
					printPageEventArgs.Graphics.Dispose();
					printPageEventArgs.SetGraphics(null);
				}
				if (printPageEventArgs.Cancel)
				{
					return true;
				}
				if (!printPageEventArgs.HasMorePages)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0001E5F4 File Offset: 0x0001C7F4
		private PrintPageEventArgs CreatePrintPageEvent(PageSettings pageSettings)
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			Rectangle bounds = pageSettings.GetBounds(this.modeHandle);
			Rectangle marginBounds = new Rectangle(pageSettings.Margins.Left, pageSettings.Margins.Top, bounds.Width - (pageSettings.Margins.Left + pageSettings.Margins.Right), bounds.Height - (pageSettings.Margins.Top + pageSettings.Margins.Bottom));
			return new PrintPageEventArgs(null, marginBounds, bounds, pageSettings);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001E683 File Offset: 0x0001C883
		public virtual void OnStartPrint(PrintDocument document, PrintEventArgs e)
		{
			IntSecurity.AllPrintingAndUnmanagedCode.Assert();
			this.modeHandle = (PrintController.SafeDeviceModeHandle)document.PrinterSettings.GetHdevmode(document.DefaultPageSettings);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0001C49C File Offset: 0x0001A69C
		public virtual Graphics OnStartPage(PrintDocument document, PrintPageEventArgs e)
		{
			return null;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00015265 File Offset: 0x00013465
		public virtual void OnEndPage(PrintDocument document, PrintPageEventArgs e)
		{
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0001E6AB File Offset: 0x0001C8AB
		public virtual void OnEndPrint(PrintDocument document, PrintEventArgs e)
		{
			IntSecurity.UnmanagedCode.Assert();
			if (this.modeHandle != null)
			{
				this.modeHandle.Close();
			}
		}

		// Token: 0x040006BE RID: 1726
		internal PrintController.SafeDeviceModeHandle modeHandle;

		// Token: 0x0200011E RID: 286
		[SecurityCritical]
		internal sealed class SafeDeviceModeHandle : SafeHandle
		{
			// Token: 0x06000F50 RID: 3920 RVA: 0x0002DA43 File Offset: 0x0002BC43
			private SafeDeviceModeHandle() : base(IntPtr.Zero, true)
			{
			}

			// Token: 0x06000F51 RID: 3921 RVA: 0x00029D4D File Offset: 0x00027F4D
			internal SafeDeviceModeHandle(IntPtr handle) : base(IntPtr.Zero, true)
			{
				base.SetHandle(handle);
			}

			// Token: 0x170003E7 RID: 999
			// (get) Token: 0x06000F52 RID: 3922 RVA: 0x00029DC8 File Offset: 0x00027FC8
			public override bool IsInvalid
			{
				get
				{
					return this.handle == IntPtr.Zero;
				}
			}

			// Token: 0x06000F53 RID: 3923 RVA: 0x0002DA51 File Offset: 0x0002BC51
			[SecurityCritical]
			protected override bool ReleaseHandle()
			{
				if (!this.IsInvalid)
				{
					SafeNativeMethods.GlobalFree(new HandleRef(this, this.handle));
				}
				this.handle = IntPtr.Zero;
				return true;
			}

			// Token: 0x06000F54 RID: 3924 RVA: 0x00029DDA File Offset: 0x00027FDA
			public static implicit operator IntPtr(PrintController.SafeDeviceModeHandle handle)
			{
				if (handle != null)
				{
					return handle.handle;
				}
				return IntPtr.Zero;
			}

			// Token: 0x06000F55 RID: 3925 RVA: 0x0002DA79 File Offset: 0x0002BC79
			public static explicit operator PrintController.SafeDeviceModeHandle(IntPtr handle)
			{
				return new PrintController.SafeDeviceModeHandle(handle);
			}
		}
	}
}
