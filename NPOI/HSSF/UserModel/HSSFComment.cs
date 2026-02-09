using System;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000351 RID: 849
	[Serializable]
	public class HSSFComment : HSSFTextbox, IComment
	{
		// Token: 0x0600211B RID: 8475 RVA: 0x0007066F File Offset: 0x0006E86F
		public HSSFComment(EscherContainerRecord spContainer, ObjRecord objRecord, TextObjectRecord textObjectRecord, NoteRecord _note) : base(spContainer, objRecord, textObjectRecord)
		{
			this._note = _note;
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x00070684 File Offset: 0x0006E884
		public HSSFComment(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			this._note = this.CreateNoteRecord();
			base.FillColor = 134217808;
			this.Visible = false;
			this.Author = "";
			CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)base.GetObjRecord().SubRecords[0];
			commonObjectDataSubRecord.ObjectType = CommonObjectType.Comment;
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x000706E1 File Offset: 0x0006E8E1
		public HSSFComment(NoteRecord note, TextObjectRecord txo) : this(null, new HSSFClientAnchor())
		{
			this._note = note;
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x000706F6 File Offset: 0x0006E8F6
		internal override void AfterInsert(HSSFPatriarch patriarch)
		{
			base.AfterInsert(patriarch);
			patriarch.GetBoundAggregate().AddTailRecord(this.NoteRecord);
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x00070710 File Offset: 0x0006E910
		protected override EscherContainerRecord CreateSpContainer()
		{
			EscherContainerRecord escherContainerRecord = base.CreateSpContainer();
			EscherOptRecord escherOptRecord = (EscherOptRecord)escherContainerRecord.GetChildById(-4085);
			escherOptRecord.RemoveEscherProperty(129);
			escherOptRecord.RemoveEscherProperty(131);
			escherOptRecord.RemoveEscherProperty(130);
			escherOptRecord.RemoveEscherProperty(132);
			escherOptRecord.SetEscherProperty(new EscherSimpleProperty(959, false, false, 655362));
			return escherContainerRecord;
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x0007077C File Offset: 0x0006E97C
		protected override ObjRecord CreateObjRecord()
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = (CommonObjectType)202;
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = false;
			commonObjectDataSubRecord.IsAutoline = true;
			NoteStructureSubRecord o = new NoteStructureSubRecord();
			EndSubRecord o2 = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			objRecord.AddSubRecord(o2);
			return objRecord;
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x000707E0 File Offset: 0x0006E9E0
		private NoteRecord CreateNoteRecord()
		{
			return new NoteRecord
			{
				Flags = 0,
				Author = ""
			};
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x00070806 File Offset: 0x0006EA06
		// (set) Token: 0x06002123 RID: 8483 RVA: 0x00070810 File Offset: 0x0006EA10
		public override int ShapeId
		{
			get
			{
				return base.ShapeId;
			}
			set
			{
				if (value > 65535)
				{
					throw new ArgumentException("Cannot add more than 65535 shapes");
				}
				base.ShapeId = value;
				CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)base.GetObjRecord().SubRecords[0];
				commonObjectDataSubRecord.ObjectId = value;
				this._note.ShapeId = value;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06002124 RID: 8484 RVA: 0x00070861 File Offset: 0x0006EA61
		// (set) Token: 0x06002125 RID: 8485 RVA: 0x00070871 File Offset: 0x0006EA71
		public bool Visible
		{
			get
			{
				return this._note.Flags == 2;
			}
			set
			{
				if (this._note != null)
				{
					this._note.Flags = (value ? 2 : 0);
				}
				this.SetHidden(!value);
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x00070897 File Offset: 0x0006EA97
		// (set) Token: 0x06002127 RID: 8487 RVA: 0x000708A4 File Offset: 0x0006EAA4
		public int Row
		{
			get
			{
				return this._note.Row;
			}
			set
			{
				if (this._note != null)
				{
					this._note.Row = value;
				}
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x000708BA File Offset: 0x0006EABA
		// (set) Token: 0x06002129 RID: 8489 RVA: 0x000708C7 File Offset: 0x0006EAC7
		public int Column
		{
			get
			{
				return this._note.Column;
			}
			set
			{
				if (this._note != null)
				{
					this._note.Column = value;
				}
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x000708DD File Offset: 0x0006EADD
		// (set) Token: 0x0600212B RID: 8491 RVA: 0x000708EA File Offset: 0x0006EAEA
		public string Author
		{
			get
			{
				return this._note.Author;
			}
			set
			{
				if (this._note != null)
				{
					this._note.Author = value;
				}
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x00070900 File Offset: 0x0006EB00
		internal NoteRecord NoteRecord
		{
			get
			{
				return this._note;
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x00070908 File Offset: 0x0006EB08
		public bool HasPosition
		{
			get
			{
				return this._note != null && this.Column >= 0 && this.Row >= 0;
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x0600212E RID: 8494 RVA: 0x0007092C File Offset: 0x0006EB2C
		public IClientAnchor ClientAnchor
		{
			get
			{
				HSSFAnchor anchor = base.Anchor;
				if (anchor is IClientAnchor)
				{
					return (IClientAnchor)anchor;
				}
				throw new InvalidCastException("Anchor can not be changed in " + typeof(IClientAnchor).Name);
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x0007096D File Offset: 0x0006EB6D
		// (set) Token: 0x06002130 RID: 8496 RVA: 0x00070975 File Offset: 0x0006EB75
		public override int ShapeType
		{
			get
			{
				return base.ShapeType;
			}
			set
			{
				throw new InvalidOperationException("Shape type can not be changed in " + base.GetType().Name);
			}
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x00070991 File Offset: 0x0006EB91
		internal override void AfterRemove(HSSFPatriarch patriarch)
		{
			base.AfterRemove(patriarch);
			patriarch.GetBoundAggregate().RemoveTailRecord(this.NoteRecord);
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x000709AC File Offset: 0x0006EBAC
		internal override HSSFShape CloneShape()
		{
			TextObjectRecord textObjectRecord = (TextObjectRecord)base.GetTextObjectRecord().CloneViaReserialise();
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			byte[] data = base.GetEscherContainer().Serialize();
			escherContainerRecord.FillFields(data, 0, new DefaultEscherRecordFactory());
			ObjRecord objRecord = (ObjRecord)base.GetObjRecord().CloneViaReserialise();
			NoteRecord note = (NoteRecord)this.NoteRecord.CloneViaReserialise();
			return new HSSFComment(escherContainerRecord, objRecord, textObjectRecord, note);
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x00070A18 File Offset: 0x0006EC18
		public void SetBackgroundImage(int pictureIndex)
		{
			base.SetPropertyValue(new EscherSimpleProperty(390, false, true, pictureIndex));
			base.SetPropertyValue(new EscherSimpleProperty(384, false, false, 3));
			EscherBSERecord bserecord = ((HSSFWorkbook)base.Patriarch.Sheet.Workbook).Workbook.GetBSERecord(pictureIndex);
			bserecord.Ref++;
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x00070A7C File Offset: 0x0006EC7C
		public void ResetBackgroundImage()
		{
			EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(390);
			if (escherSimpleProperty != null)
			{
				EscherBSERecord bserecord = ((HSSFWorkbook)base.Patriarch.Sheet.Workbook).Workbook.GetBSERecord(escherSimpleProperty.PropertyValue);
				bserecord.Ref--;
				base.GetOptRecord().RemoveEscherProperty(390);
			}
			base.SetPropertyValue(new EscherSimpleProperty(384, false, false, 0));
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x00070AFC File Offset: 0x0006ECFC
		public int GetBackgroundImageId()
		{
			EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(390);
			if (escherSimpleProperty != null)
			{
				return escherSimpleProperty.PropertyValue;
			}
			return 0;
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x00070B2C File Offset: 0x0006ED2C
		private void SetHidden(bool value)
		{
			EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)base.GetOptRecord().Lookup(959);
			if (value)
			{
				base.SetPropertyValue(new EscherSimpleProperty(959, false, false, escherSimpleProperty.PropertyValue | 16777218));
				return;
			}
			base.SetPropertyValue(new EscherSimpleProperty(959, false, false, escherSimpleProperty.PropertyValue & -16777219));
		}

		// Token: 0x0400118C RID: 4492
		private const int FILL_TYPE_SOLID = 0;

		// Token: 0x0400118D RID: 4493
		private const int FILL_TYPE_PICTURE = 3;

		// Token: 0x0400118E RID: 4494
		private const int GROUP_SHAPE_PROPERTY_DEFAULT_VALUE = 655362;

		// Token: 0x0400118F RID: 4495
		private const int GROUP_SHAPE_HIDDEN_MASK = 16777218;

		// Token: 0x04001190 RID: 4496
		private const int GROUP_SHAPE_NOT_HIDDEN_MASK = -16777219;

		// Token: 0x04001191 RID: 4497
		private NoteRecord _note;
	}
}
