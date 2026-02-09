using System;
using System.Collections;
using System.ComponentModel;
using System.Design;
using System.Drawing.Design;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F6 RID: 758
	public class ImageListImageEditor : ImageEditor
	{
		// Token: 0x06001E42 RID: 7746 RVA: 0x000B6EDD File Offset: 0x000B50DD
		protected override Type[] GetImageExtenders()
		{
			return ImageListImageEditor.imageExtenders;
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000B6EE4 File Offset: 0x000B50E4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			ArrayList arrayList = new ArrayList();
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					if (this.fileDialog == null)
					{
						this.fileDialog = new OpenFileDialog();
						this.fileDialog.Multiselect = true;
						string text = ImageEditor.CreateFilterEntry(this);
						for (int i = 0; i < this.GetImageExtenders().Length; i++)
						{
							ImageEditor imageEditor = (ImageEditor)Activator.CreateInstance(this.GetImageExtenders()[i], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null);
							Type type = base.GetType();
							Type type2 = imageEditor.GetType();
							if (!type.Equals(type2) && imageEditor != null && type.IsInstanceOfType(imageEditor))
							{
								text = text + "|" + ImageEditor.CreateFilterEntry(imageEditor);
							}
						}
						this.fileDialog.Filter = text;
					}
					IntPtr focus = UnsafeNativeMethods.GetFocus();
					try
					{
						if (this.fileDialog.ShowDialog() == DialogResult.OK)
						{
							foreach (string text2 in this.fileDialog.FileNames)
							{
								FileStream stream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.Read);
								ImageListImage imageListImage = this.LoadImageFromStream(stream, text2.EndsWith(".ico"));
								imageListImage.Name = Path.GetFileName(text2);
								arrayList.Add(imageListImage);
							}
						}
					}
					finally
					{
						if (focus != IntPtr.Zero)
						{
							UnsafeNativeMethods.SetFocus(new HandleRef(null, focus));
						}
					}
				}
				return arrayList;
			}
			return value;
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000B7064 File Offset: 0x000B5264
		protected override string GetFileDialogDescription()
		{
			return SR.GetString("imageFileDescription");
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000B7070 File Offset: 0x000B5270
		private ImageListImage LoadImageFromStream(Stream stream, bool imageIsIcon)
		{
			byte[] buffer = new byte[stream.Length];
			stream.Read(buffer, 0, (int)stream.Length);
			MemoryStream stream2 = new MemoryStream(buffer);
			return ImageListImage.ImageListImageFromStream(stream2, imageIsIcon);
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000B70A8 File Offset: 0x000B52A8
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Value is ImageListImage)
			{
				e = new PaintValueEventArgs(e.Context, ((ImageListImage)e.Value).Image, e.Graphics, e.Bounds);
			}
			base.PaintValue(e);
		}

		// Token: 0x040017C6 RID: 6086
		internal static Type[] imageExtenders = new Type[]
		{
			typeof(BitmapEditor)
		};

		// Token: 0x040017C7 RID: 6087
		private OpenFileDialog fileDialog;
	}
}
