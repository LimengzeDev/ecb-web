using System;
using System.IO;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x020000A9 RID: 169
	public class EscherComplexProperty : EscherProperty
	{
		// Token: 0x06000535 RID: 1333 RVA: 0x0000D294 File Offset: 0x0000B494
		public EscherComplexProperty(short id, byte[] complexData) : base(id)
		{
			this.complexData = complexData;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0000D2B0 File Offset: 0x0000B4B0
		public EscherComplexProperty(short propertyNumber, bool isBlipId, byte[] complexData) : base(propertyNumber, true, isBlipId)
		{
			this.complexData = complexData;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0000D2CE File Offset: 0x0000B4CE
		public override int SerializeSimplePart(byte[] data, int pos)
		{
			LittleEndian.PutShort(data, pos, this.Id);
			LittleEndian.PutInt(data, pos + 2, this.complexData.Length);
			return 6;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0000D2EF File Offset: 0x0000B4EF
		public override int SerializeComplexPart(byte[] data, int pos)
		{
			Array.Copy(this.complexData, 0, data, pos, this.complexData.Length);
			return this.complexData.Length;
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0000D30F File Offset: 0x0000B50F
		public byte[] ComplexData
		{
			get
			{
				return this.complexData;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0000D318 File Offset: 0x0000B518
		public override bool Equals(object o)
		{
			if (this == o)
			{
				return true;
			}
			if (!(o is EscherComplexProperty))
			{
				return false;
			}
			EscherComplexProperty escherComplexProperty = (EscherComplexProperty)o;
			return Arrays.Equals(this.complexData, escherComplexProperty.complexData);
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0000D352 File Offset: 0x0000B552
		public override int PropertySize
		{
			get
			{
				return 6 + this.complexData.Length;
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0000D35E File Offset: 0x0000B55E
		public override int GetHashCode()
		{
			return (int)(this.Id * 11);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0000D36C File Offset: 0x0000B56C
		public override string ToString()
		{
			MemoryStream memoryStream = new MemoryStream();
			string text;
			try
			{
				HexDump.Dump(this.complexData, 0L, memoryStream, 0);
				text = memoryStream.ToString();
			}
			catch (Exception ex)
			{
				text = ex.ToString();
			}
			finally
			{
				try
				{
					memoryStream.Close();
				}
				catch (IOException)
				{
				}
			}
			return string.Concat(new object[]
			{
				"propNum: ",
				this.PropertyNumber,
				", propName: ",
				EscherProperties.GetPropertyName(this.PropertyNumber),
				", complex: ",
				this.IsComplex,
				", blipId: ",
				this.IsBlipId,
				", data: ",
				Environment.NewLine,
				text
			});
		}

		// Token: 0x0400025B RID: 603
		protected byte[] complexData = new byte[0];
	}
}
