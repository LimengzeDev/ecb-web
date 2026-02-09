using System;
using System.Collections;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x020001BC RID: 444
	public class CommentShape : TextboxShape
	{
		// Token: 0x060010F4 RID: 4340 RVA: 0x0002D198 File Offset: 0x0002B398
		public CommentShape(HSSFComment hssfShape, int shapeId) : base(hssfShape, shapeId)
		{
			this.note = this.CreateNoteRecord(hssfShape, shapeId);
			ObjRecord objRecord = this.ObjRecord;
			IList subRecords = objRecord.GetSubRecords();
			int num = 0;
			for (int i = 0; i < subRecords.Count; i++)
			{
				object obj = subRecords[i];
				if (obj is CommonObjectDataSubRecord)
				{
					CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)obj;
					commonObjectDataSubRecord.IsAutoFill = false;
					num = i;
				}
			}
			NoteStructureSubRecord element = new NoteStructureSubRecord();
			objRecord.AddSubRecord(num + 1, element);
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0002D214 File Offset: 0x0002B414
		private NoteRecord CreateNoteRecord(HSSFComment shape, int shapeId)
		{
			return new NoteRecord
			{
				Column = shape.Column,
				Row = (int)((short)shape.Row),
				Flags = (shape.Visible ? NoteRecord.NOTE_VISIBLE : NoteRecord.NOTE_HIDDEN),
				ShapeId = (short)shapeId,
				Author = ((shape.Author == null) ? "" : shape.Author)
			};
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0002D280 File Offset: 0x0002B480
		protected override int AddStandardOptions(HSSFShape shape, EscherOptRecord opt)
		{
			base.AddStandardOptions(shape, opt);
			IList list = (IList)opt.EscherProperties.Clone();
			foreach (object obj in list)
			{
				EscherProperty escherProperty = (EscherProperty)obj;
				short id = escherProperty.Id;
				if (id <= 387)
				{
					switch (id)
					{
					case 129:
					case 130:
					case 131:
					case 132:
						break;
					default:
						if (id != 387)
						{
							continue;
						}
						break;
					}
				}
				else if (id != 448 && id != 959)
				{
					continue;
				}
				opt.EscherProperties.Remove(escherProperty);
			}
			HSSFComment hssfcomment = (HSSFComment)shape;
			opt.AddEscherProperty(new EscherSimpleProperty(959, hssfcomment.Visible ? 655360 : 655362));
			opt.AddEscherProperty(new EscherSimpleProperty(575, 196611));
			opt.AddEscherProperty(new EscherSimpleProperty(513, 0));
			opt.SortProperties();
			return opt.EscherProperties.Count;
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0002D37D File Offset: 0x0002B57D
		public NoteRecord NoteRecord
		{
			get
			{
				return this.note;
			}
		}

		// Token: 0x04000760 RID: 1888
		private NoteRecord note;
	}
}
