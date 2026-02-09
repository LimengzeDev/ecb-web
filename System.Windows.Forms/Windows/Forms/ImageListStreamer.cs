using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000286 RID: 646
	[Serializable]
	public sealed class ImageListStreamer : ISerializable, IDisposable
	{
		// Token: 0x060026A9 RID: 9897 RVA: 0x000B6EC9 File Offset: 0x000B50C9
		internal ImageListStreamer(ImageList il)
		{
			this.imageList = il;
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000B6ED8 File Offset: 0x000B50D8
		private ImageListStreamer(SerializationInfo info, StreamingContext context)
		{
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			if (enumerator == null)
			{
				return;
			}
			while (enumerator.MoveNext())
			{
				if (string.Equals(enumerator.Name, "Data", StringComparison.OrdinalIgnoreCase))
				{
					byte[] array = (byte[])enumerator.Value;
					if (array != null)
					{
						IntPtr userCookie = UnsafeNativeMethods.ThemingScope.Activate();
						try
						{
							MemoryStream dataStream = new MemoryStream(this.Decompress(array));
							object obj = ImageListStreamer.internalSyncObject;
							lock (obj)
							{
								SafeNativeMethods.InitCommonControls();
								this.nativeImageList = new ImageList.NativeImageList(SafeNativeMethods.ImageList_Read(new UnsafeNativeMethods.ComStreamFromDataStream(dataStream)));
							}
						}
						finally
						{
							UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
						}
						if (this.nativeImageList.Handle == IntPtr.Zero)
						{
							throw new InvalidOperationException(SR.GetString("ImageListStreamerLoadFailed"));
						}
					}
				}
			}
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000B6FC4 File Offset: 0x000B51C4
		private byte[] Compress(byte[] input)
		{
			int num = 0;
			int i = 0;
			int num2 = 0;
			while (i < input.Length)
			{
				byte b = input[i++];
				byte b2 = 1;
				while (i < input.Length && input[i] == b && b2 < 255)
				{
					b2 += 1;
					i++;
				}
				num += 2;
			}
			byte[] array = new byte[num + ImageListStreamer.HEADER_MAGIC.Length];
			Buffer.BlockCopy(ImageListStreamer.HEADER_MAGIC, 0, array, 0, ImageListStreamer.HEADER_MAGIC.Length);
			int num3 = ImageListStreamer.HEADER_MAGIC.Length;
			i = 0;
			while (i < input.Length)
			{
				byte b3 = input[i++];
				byte b4 = 1;
				while (i < input.Length && input[i] == b3 && b4 < 255)
				{
					b4 += 1;
					i++;
				}
				array[num3 + num2++] = b4;
				array[num3 + num2++] = b3;
			}
			return array;
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x000B7090 File Offset: 0x000B5290
		private byte[] Decompress(byte[] input)
		{
			int num = 0;
			int num2 = 0;
			if (input.Length < ImageListStreamer.HEADER_MAGIC.Length)
			{
				return input;
			}
			int i;
			for (i = 0; i < ImageListStreamer.HEADER_MAGIC.Length; i++)
			{
				if (input[i] != ImageListStreamer.HEADER_MAGIC[i])
				{
					return input;
				}
			}
			for (i = ImageListStreamer.HEADER_MAGIC.Length; i < input.Length; i += 2)
			{
				num += (int)input[i];
			}
			byte[] array = new byte[num];
			i = ImageListStreamer.HEADER_MAGIC.Length;
			while (i < input.Length)
			{
				byte b = input[i++];
				byte b2 = input[i++];
				int j = num2;
				int num3 = num2 + (int)b;
				while (j < num3)
				{
					array[j++] = b2;
				}
				num2 += (int)b;
			}
			return array;
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000B7138 File Offset: 0x000B5338
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			MemoryStream memoryStream = new MemoryStream();
			IntPtr intPtr = IntPtr.Zero;
			if (this.imageList != null)
			{
				intPtr = this.imageList.Handle;
			}
			else if (this.nativeImageList != null)
			{
				intPtr = this.nativeImageList.Handle;
			}
			if (intPtr == IntPtr.Zero || !this.WriteImageList(intPtr, memoryStream))
			{
				throw new InvalidOperationException(SR.GetString("ImageListStreamerSaveFailed"));
			}
			si.AddValue("Data", this.Compress(memoryStream.ToArray()));
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x000B71B9 File Offset: 0x000B53B9
		internal ImageList.NativeImageList GetNativeImageList()
		{
			return this.nativeImageList;
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x000B71C4 File Offset: 0x000B53C4
		private bool WriteImageList(IntPtr imagelistHandle, Stream stream)
		{
			try
			{
				int num = SafeNativeMethods.ImageList_WriteEx(new HandleRef(this, imagelistHandle), 1, new UnsafeNativeMethods.ComStreamFromDataStream(stream));
				return num == 0;
			}
			catch (EntryPointNotFoundException)
			{
			}
			return SafeNativeMethods.ImageList_Write(new HandleRef(this, imagelistHandle), new UnsafeNativeMethods.ComStreamFromDataStream(stream));
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x000B7214 File Offset: 0x000B5414
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x000B7223 File Offset: 0x000B5423
		private void Dispose(bool disposing)
		{
			if (disposing && this.nativeImageList != null)
			{
				this.nativeImageList.Dispose();
				this.nativeImageList = null;
			}
		}

		// Token: 0x0400104F RID: 4175
		private static readonly byte[] HEADER_MAGIC = new byte[]
		{
			77,
			83,
			70,
			116
		};

		// Token: 0x04001050 RID: 4176
		private static object internalSyncObject = new object();

		// Token: 0x04001051 RID: 4177
		private ImageList imageList;

		// Token: 0x04001052 RID: 4178
		private ImageList.NativeImageList nativeImageList;
	}
}
