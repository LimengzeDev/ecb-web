using System;
using System.IO;
using System.Text;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000313 RID: 787
	public class POIFSDocumentPath
	{
		// Token: 0x06001DC2 RID: 7618 RVA: 0x00067C21 File Offset: 0x00065E21
		public POIFSDocumentPath()
		{
			this.components = new string[0];
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x00067C38 File Offset: 0x00065E38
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

		// Token: 0x06001DC4 RID: 7620 RVA: 0x00067C9C File Offset: 0x00065E9C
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
					if (components[j] == null)
					{
						throw new ArgumentException("components cannot contain null");
					}
					int length = components[j].Length;
					this.components[j + path.components.Length] = components[j];
				}
			}
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x00067D40 File Offset: 0x00065F40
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

		// Token: 0x06001DC6 RID: 7622 RVA: 0x00067DB7 File Offset: 0x00065FB7
		public virtual string GetComponent(int n)
		{
			return this.components[n];
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x00067DC4 File Offset: 0x00065FC4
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

		// Token: 0x06001DC8 RID: 7624 RVA: 0x00067E0C File Offset: 0x0006600C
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

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x00067E64 File Offset: 0x00066064
		public virtual int Length
		{
			get
			{
				return this.components.Length;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x00067E70 File Offset: 0x00066070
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

		// Token: 0x040010BA RID: 4282
		private string[] components;

		// Token: 0x040010BB RID: 4283
		private int hashcode;
	}
}
