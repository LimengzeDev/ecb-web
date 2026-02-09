using System;
using System.Collections.Generic;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000181 RID: 385
	[Obsolete]
	public class CommentShape : TextboxShape
	{
		// Token: 0x06000B90 RID: 2960 RVA: 0x0002C67C File Offset: 0x0002A87C
		public CommentShape(HSSFComment hssfShape, int shapeId) : base(hssfShape, shapeId)
		{
			this.note = this.CreateNoteRecord(hssfShape, shapeId);
			ObjRecord objRecord = this.ObjRecord;
			List<SubRecord> subRecords = objRecord.SubRecords;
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

		// Token: 0x06000B91 RID: 2961 RVA: 0x0002C6F8 File Offset: 0x0002A8F8
		private NoteRecord CreateNoteRecord(HSSFComment shape, int shapeId)
		{
			return new NoteRecord
			{
				Column = shape.Column,
				Row = shape.Row,
				Flags = (shape.Visible ? 2 : 0),
				ShapeId = shapeId,
				Author = ((shape.Author == null) ? "" : shape.Author)
			};
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0002C758 File Offset: 0x0002A958
		protected override int AddStandardOptions(HSSFShape shape, EscherOptRecord opt)
		{
			base.AddStandardOptions(shape, opt);
			int i = 0;
			while (i < opt.EscherProperties.Count)
			{
				EscherProperty escherProperty = opt.EscherProperties[i];
				short id = escherProperty.Id;
				if (id <= 387)
				{
					switch (id)
					{
					case 129:
					case 130:
					case 131:
					case 132:
						goto IL_5F;
					default:
						if (id == 387)
						{
							goto IL_5F;
						}
						break;
					}
				}
				else if (id == 448 || id == 959)
				{
					goto IL_5F;
				}
				IL_70:
				i++;
				continue;
				IL_5F:
				opt.EscherProperties.Remove(escherProperty);
				i--;
				goto IL_70;
			}
			HSSFComment hssfcomment = (HSSFComment)shape;
			opt.AddEscherProperty(new EscherSimpleProperty(959, hssfcomment.Visible ? 655360 : 655362));
			opt.AddEscherProperty(new EscherSimpleProperty(575, 196611));
			opt.AddEscherProperty(new EscherSimpleProperty(513, 0));
			opt.SortProperties();
			return opt.EscherProperties.Count;
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0002C849 File Offset: 0x0002AA49
		public NoteRecord NoteRecord
		{
			get
			{
				return this.note;
			}
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0002C851 File Offset: 0x0002AA51
		protected override int GetCmoObjectId(int shapeId)
		{
			return shapeId;
		}

		// Token: 0x040007B7 RID: 1975
		private NoteRecord note;
	}
}
