using System;
using System.Collections;
using System.IO;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.EventModel
{
	// Token: 0x02000371 RID: 881
	public class ModelFactory : ERFListener
	{
		// Token: 0x06002085 RID: 8325 RVA: 0x0005E67C File Offset: 0x0005C87C
		public ModelFactory()
		{
			this.listeners = new ArrayList(1);
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x0005E690 File Offset: 0x0005C890
		public void RegisterListener(ModelFactoryListener listener)
		{
			this.listeners.Add(listener);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x0005E6A0 File Offset: 0x0005C8A0
		public void Run(Stream stream)
		{
			EventRecordFactory eventRecordFactory = new EventRecordFactory(this, null);
			this.lastEOF = true;
			eventRecordFactory.ProcessRecords(stream);
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x0005E6C4 File Offset: 0x0005C8C4
		public bool ProcessRecord(Record rec)
		{
			if (rec.Sid == 2057)
			{
				if (!this.lastEOF)
				{
					throw new Exception("Not yet handled embedded models");
				}
				BOFRecord bofrecord = (BOFRecord)rec;
				int type = bofrecord.Type;
				if (type != 5)
				{
					if (type != 16)
					{
						throw new Exception("Unsupported model type " + bofrecord.GetType());
					}
					this.currentmodel = InternalSheet.CreateSheet();
				}
				else
				{
					this.currentmodel = new InternalWorkbook();
				}
			}
			if (rec.Sid == 10)
			{
				this.lastEOF = true;
				this.ThrowEvent(this.currentmodel);
			}
			else
			{
				this.lastEOF = false;
			}
			return true;
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x0005E764 File Offset: 0x0005C964
		private void ThrowEvent(Model model)
		{
			foreach (object obj in this.listeners)
			{
				ModelFactoryListener modelFactoryListener = (ModelFactoryListener)obj;
				modelFactoryListener.Process(model);
			}
		}

		// Token: 0x04000FA1 RID: 4001
		private Model currentmodel;

		// Token: 0x04000FA2 RID: 4002
		private bool lastEOF;

		// Token: 0x04000FA3 RID: 4003
		public IList listeners;
	}
}
