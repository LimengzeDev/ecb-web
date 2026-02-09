using System;
using System.Security.Cryptography;

namespace ICSharpCode.SharpZipLib.Encryption
{
	// Token: 0x02000022 RID: 34
	internal class PkzipClassicDecryptCryptoTransform : PkzipClassicCryptoBase, ICryptoTransform, IDisposable
	{
		// Token: 0x060000ED RID: 237 RVA: 0x000082C4 File Offset: 0x000072C4
		internal PkzipClassicDecryptCryptoTransform(byte[] keyBlock)
		{
			base.SetKeys(keyBlock);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000082E0 File Offset: 0x000072E0
		public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			byte[] array = new byte[inputCount];
			this.TransformBlock(inputBuffer, inputOffset, inputCount, array, 0);
			return array;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00008304 File Offset: 0x00007304
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			for (int i = inputOffset; i < inputOffset + inputCount; i++)
			{
				byte b = inputBuffer[i] ^ base.TransformByte();
				outputBuffer[outputOffset++] = b;
				base.UpdateKeys(b);
			}
			return inputCount;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00008340 File Offset: 0x00007340
		public bool CanReuseTransform
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00008350 File Offset: 0x00007350
		public int InputBlockSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00008360 File Offset: 0x00007360
		public int OutputBlockSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00008370 File Offset: 0x00007370
		public bool CanTransformMultipleBlocks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00008380 File Offset: 0x00007380
		public void Dispose()
		{
			base.Reset();
		}
	}
}
