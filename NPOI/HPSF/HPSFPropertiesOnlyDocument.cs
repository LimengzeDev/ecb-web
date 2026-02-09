using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.FileSystem;

namespace NPOI.HPSF
{
	// Token: 0x02000016 RID: 22
	public class HPSFPropertiesOnlyDocument : POIDocument
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00003831 File Offset: 0x00001A31
		public HPSFPropertiesOnlyDocument(NPOIFSFileSystem fs) : base(fs.Root)
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000383F File Offset: 0x00001A3F
		public HPSFPropertiesOnlyDocument(POIFSFileSystem fs) : base(fs)
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003848 File Offset: 0x00001A48
		public override void Write(Stream out1)
		{
			POIFSFileSystem poifsfileSystem = new POIFSFileSystem();
			List<string> list = new List<string>(1);
			base.WriteProperties(poifsfileSystem, list);
			EntryUtils.CopyNodes(this.directory, poifsfileSystem.Root, list);
			poifsfileSystem.WriteFileSystem(out1);
		}
	}
}
