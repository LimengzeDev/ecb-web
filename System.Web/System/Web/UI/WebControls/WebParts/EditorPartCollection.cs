using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000539 RID: 1337
	public sealed class EditorPartCollection : ReadOnlyCollectionBase
	{
		// Token: 0x0600444A RID: 17482 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public EditorPartCollection()
		{
		}

		// Token: 0x0600444B RID: 17483 RVA: 0x000E22EF File Offset: 0x000E04EF
		public EditorPartCollection(ICollection editorParts)
		{
			this.Initialize(null, editorParts);
		}

		// Token: 0x0600444C RID: 17484 RVA: 0x000E22FF File Offset: 0x000E04FF
		public EditorPartCollection(EditorPartCollection existingEditorParts, ICollection editorParts)
		{
			this.Initialize(existingEditorParts, editorParts);
		}

		// Token: 0x17001410 RID: 5136
		public EditorPart this[int index]
		{
			get
			{
				return (EditorPart)base.InnerList[index];
			}
		}

		// Token: 0x0600444E RID: 17486 RVA: 0x000DCE24 File Offset: 0x000DB024
		internal int Add(EditorPart value)
		{
			return base.InnerList.Add(value);
		}

		// Token: 0x0600444F RID: 17487 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(EditorPart editorPart)
		{
			return base.InnerList.Contains(editorPart);
		}

		// Token: 0x06004450 RID: 17488 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(EditorPart[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x06004451 RID: 17489 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(EditorPart editorPart)
		{
			return base.InnerList.IndexOf(editorPart);
		}

		// Token: 0x06004452 RID: 17490 RVA: 0x000E2324 File Offset: 0x000E0524
		private void Initialize(EditorPartCollection existingEditorParts, ICollection editorParts)
		{
			if (existingEditorParts != null)
			{
				foreach (object obj in existingEditorParts)
				{
					EditorPart value = (EditorPart)obj;
					base.InnerList.Add(value);
				}
			}
			if (editorParts != null)
			{
				foreach (object obj2 in editorParts)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "editorParts");
					}
					if (!(obj2 is EditorPart))
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
						{
							"EditorPart"
						}), "editorParts");
					}
					base.InnerList.Add(obj2);
				}
			}
		}

		// Token: 0x04002623 RID: 9763
		public static readonly EditorPartCollection Empty = new EditorPartCollection();
	}
}
