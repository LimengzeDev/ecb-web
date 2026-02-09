using System;
using System.IO;
using System.Text;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000019 RID: 25
	public class POIFSDocumentPath
	{
		// Token: 0x060000DD RID: 221 RVA: 0x0000366E File Offset: 0x0000186E
		public POIFSDocumentPath()
		{
			this.components = new string[0];
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003684 File Offset: 0x00001884
		public POIFSDocumentPath(string[] components)
		{
			if (components == null)
			{
				this.components = new string[0];
				return;
			}
			this.components = new string[components.Length];
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] == null || components[i].Length == 0)
				{
					throw new ArgumentException("components cannot contain null or empty strings");
				}
				this.components[i] = components[i];
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000036E8 File Offset: 0x000018E8
		public POIFSDocumentPath(POIFSDocumentPath path, string[] components)
		{
			if (components == null)
			{
				this.components = new string[path.components.Length];
			}
			else
			{
				this.components = new string[path.components.Length + components.Length];
			}
			for (int i = 0; i < path.components.Length; i++)
			{
				this.components[i] = path.components[i];
			}
			if (components != null)
			{
				for (int j = 0; j < components.Length; j++)
				{
					if (components[j] == null || components[j].Length == 0)
					{
						throw new ArgumentException("components cannot contain null or empty strings");
					}
					this.components[j + path.components.Length] = components[j];
				}
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000378C File Offset: 0x0000198C
		public override bool Equals(object o)
		{
			bool result = false;
			if (o != null && o.GetType() == base.GetType())
			{
				if (this == o)
				{
					result = true;
				}
				else
				{
					POIFSDocumentPath poifsdocumentPath = (POIFSDocumentPath)o;
					if (poifsdocumentPath.components.Length == this.components.Length)
					{
						result = true;
						for (int i = 0; i < this.components.Length; i++)
						{
							if (!poifsdocumentPath.components[i].Equals(this.components[i]))
							{
								result = false;
								break;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000037FE File Offset: 0x000019FE
		public virtual string GetComponent(int n)
		{
			return this.components[n];
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003808 File Offset: 0x00001A08
		public override int GetHashCode()
		{
			if (this.hashcode == 0)
			{
				for (int i = 0; i < this.components.Length; i++)
				{
					this.hashcode += this.components[i].GetHashCode();
				}
			}
			return this.hashcode;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003850 File Offset: 0x00001A50
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int length = this.Length;
			stringBuilder.Append(Path.DirectorySeparatorChar);
			for (int i = 0; i < length; i++)
			{
				stringBuilder.Append(this.GetComponent(i));
				if (i < length - 1)
				{
					stringBuilder.Append(Path.DirectorySeparatorChar);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000038A8 File Offset: 0x00001AA8
		public virtual int Length
		{
			get
			{
				return this.components.Length;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000038B4 File Offset: 0x00001AB4
		public virtual POIFSDocumentPath Parent
		{
			get
			{
				int num = this.components.Length - 1;
				if (num < 0)
				{
					return null;
				}
				POIFSDocumentPath poifsdocumentPath = new POIFSDocumentPath(null);
				poifsdocumentPath.components = new string[num];
				Array.Copy(this.components, 0, poifsdocumentPath.components, 0, num);
				return poifsdocumentPath;
			}
		}

		// Token: 0x04000099 RID: 153
		private string[] components;

		// Token: 0x0400009A RID: 154
		private int hashcode;
	}
}
