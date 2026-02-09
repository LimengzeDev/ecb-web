using System;
using System.Collections;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x020002E1 RID: 737
	public class POIFSReaderRegistry
	{
		// Token: 0x06001C4C RID: 7244 RVA: 0x00063855 File Offset: 0x00061A55
		public POIFSReaderRegistry()
		{
			this.omnivorousListeners = new ArrayList();
			this.selectiveListeners = new Hashtable();
			this.chosenDocumentDescriptors = new Hashtable();
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x00063880 File Offset: 0x00061A80
		public void RegisterListener(POIFSReaderListener listener, POIFSDocumentPath path, string documentName)
		{
			if (!this.omnivorousListeners.Contains(listener))
			{
				ArrayList arrayList = (ArrayList)this.selectiveListeners[listener];
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					this.selectiveListeners[listener] = arrayList;
				}
				DocumentDescriptor documentDescriptor = new DocumentDescriptor(path, documentName);
				if (arrayList.Add(documentDescriptor) >= 0)
				{
					ArrayList arrayList2 = (ArrayList)this.chosenDocumentDescriptors[documentDescriptor];
					if (arrayList2 == null)
					{
						arrayList2 = new ArrayList();
						this.chosenDocumentDescriptors[documentDescriptor] = arrayList2;
					}
					arrayList2.Add(listener);
				}
			}
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00063905 File Offset: 0x00061B05
		public void RegisterListener(POIFSReaderListener listener)
		{
			if (!this.omnivorousListeners.Contains(listener))
			{
				this.RemoveSelectiveListener(listener);
				this.omnivorousListeners.Add(listener);
			}
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x0006392C File Offset: 0x00061B2C
		public IEnumerator GetListeners(POIFSDocumentPath path, string name)
		{
			ArrayList arrayList = new ArrayList(this.omnivorousListeners);
			ArrayList arrayList2 = (ArrayList)this.chosenDocumentDescriptors[new DocumentDescriptor(path, name)];
			if (arrayList2 != null)
			{
				arrayList.AddRange(arrayList2);
			}
			return arrayList.GetEnumerator();
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x00063970 File Offset: 0x00061B70
		private void RemoveSelectiveListener(POIFSReaderListener listener)
		{
			ArrayList arrayList = (ArrayList)this.selectiveListeners[listener];
			if (arrayList != null)
			{
				this.selectiveListeners.Remove(listener);
				foreach (object obj in arrayList)
				{
					this.DropDocument(listener, (DocumentDescriptor)obj);
				}
			}
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x000639C4 File Offset: 0x00061BC4
		private void DropDocument(POIFSReaderListener listener, DocumentDescriptor descriptor)
		{
			ArrayList arrayList = (ArrayList)this.chosenDocumentDescriptors[descriptor];
			arrayList.Remove(listener);
			if (arrayList.Count == 0)
			{
				this.chosenDocumentDescriptors.Remove(descriptor);
			}
		}

		// Token: 0x0400103D RID: 4157
		private ArrayList omnivorousListeners;

		// Token: 0x0400103E RID: 4158
		private Hashtable selectiveListeners;

		// Token: 0x0400103F RID: 4159
		private Hashtable chosenDocumentDescriptors;
	}
}
