using System;
using System.Collections;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.EventFileSystem
{
	// Token: 0x02000244 RID: 580
	public class POIFSReaderRegistry
	{
		// Token: 0x0600154A RID: 5450 RVA: 0x000396AA File Offset: 0x000378AA
		public POIFSReaderRegistry()
		{
			this.omnivorousListeners = new ArrayList();
			this.selectiveListeners = new Hashtable();
			this.chosenDocumentDescriptors = new Hashtable();
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x000396D4 File Offset: 0x000378D4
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

		// Token: 0x0600154C RID: 5452 RVA: 0x00039759 File Offset: 0x00037959
		public void RegisterListener(POIFSReaderListener listener)
		{
			if (!this.omnivorousListeners.Contains(listener))
			{
				this.RemoveSelectiveListener(listener);
				this.omnivorousListeners.Add(listener);
			}
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x00039780 File Offset: 0x00037980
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

		// Token: 0x0600154E RID: 5454 RVA: 0x000397C4 File Offset: 0x000379C4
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

		// Token: 0x0600154F RID: 5455 RVA: 0x00039818 File Offset: 0x00037A18
		private void DropDocument(POIFSReaderListener listener, DocumentDescriptor descriptor)
		{
			ArrayList arrayList = (ArrayList)this.chosenDocumentDescriptors[descriptor];
			arrayList.Remove(listener);
			if (arrayList.Count == 0)
			{
				this.chosenDocumentDescriptors.Remove(descriptor);
			}
		}

		// Token: 0x04000968 RID: 2408
		private ArrayList omnivorousListeners;

		// Token: 0x04000969 RID: 2409
		private Hashtable selectiveListeners;

		// Token: 0x0400096A RID: 2410
		private Hashtable chosenDocumentDescriptors;
	}
}
