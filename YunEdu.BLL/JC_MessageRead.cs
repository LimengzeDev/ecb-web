using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200002A RID: 42
	public class JC_MessageRead
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x0000B5F8 File Offset: 0x0000A5F8
		public bool Exists(Guid MessageId, Guid UserId)
		{
			return this.dal.Exists(MessageId, UserId);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000B618 File Offset: 0x0000A618
		public bool Add(JC_MessageRead model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000B638 File Offset: 0x0000A638
		public bool Update(JC_MessageRead model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000B658 File Offset: 0x0000A658
		public bool Delete(Guid MessageId, Guid UserId)
		{
			return this.dal.Delete(MessageId, UserId);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000B678 File Offset: 0x0000A678
		public JC_MessageRead GetModel(Guid MessageId, Guid UserId)
		{
			return this.dal.GetModel(MessageId, UserId);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000B698 File Offset: 0x0000A698
		public JC_MessageRead GetModelByCache(Guid MessageId, Guid UserId)
		{
			string cacheKey = "JC_MessageReadModel-" + MessageId + UserId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(MessageId, UserId);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (JC_MessageRead)obj;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000B73C File Offset: 0x0000A73C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000B75C File Offset: 0x0000A75C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000B77C File Offset: 0x0000A77C
		public List<JC_MessageRead> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000B7B0 File Offset: 0x0000A7B0
		public List<JC_MessageRead> DataTableToList(DataTable dt)
		{
			List<JC_MessageRead> list = new List<JC_MessageRead>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_MessageRead jc_MessageRead = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_MessageRead != null)
					{
						list.Add(jc_MessageRead);
					}
				}
			}
			return list;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000B828 File Offset: 0x0000A828
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000B848 File Offset: 0x0000A848
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000B868 File Offset: 0x0000A868
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000B88C File Offset: 0x0000A88C
		public bool ReadMessage(CodeTable.MessageType messageType, string contentId, Guid userId)
		{
			JC_Message jc_Message = new JC_Message();
			bool result = false;
			JC_Message model = jc_Message.GetModel(messageType, contentId, userId, false);
			if (model != null)
			{
				if (model.SendType.Value == 1 || model.SendType.Value == 2)
				{
					JC_MessageRead model2 = this.dal.GetModel(model.Id, userId);
					if (model2 != null)
					{
						model2.IsRead = true;
						model2.ReadTime = new DateTime?(DateTime.Now);
						result = this.Update(model2);
					}
				}
			}
			else
			{
				model = jc_Message.GetModel(messageType, contentId);
				if (model != null)
				{
					if (model.SendType.Value == 3 || model.SendType.Value == 4)
					{
						result = this.Add(new JC_MessageRead
						{
							ColumnID = model.ColumnID,
							ColumnPath = model.ColumnPath,
							IsRead = true,
							MessageId = model.Id,
							ReadTime = new DateTime?(DateTime.Now),
							RoleId = Guid.Empty,
							UserId = userId,
							SchoolYear = model.SchoolYear
						});
					}
				}
			}
			return result;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000B9F8 File Offset: 0x0000A9F8
		public bool GetReadStatus(CodeTable.MessageType messageType, string contentId, Guid userId)
		{
			JC_Message jc_Message = new JC_Message();
			bool result = false;
			JC_Message model = jc_Message.GetModel(messageType, contentId, userId, false);
			if (model != null)
			{
				JC_MessageRead model2 = this.dal.GetModel(model.Id, userId);
				result = model2.IsRead;
			}
			return result;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000BA48 File Offset: 0x0000AA48
		public bool Add(Guid MessageId, Guid userId)
		{
			JC_MessageRead jc_MessageRead = new JC_MessageRead();
			aspnet_Membership model = new aspnet_Membership().GetModel(userId);
			if (model != null)
			{
				JC_TermInfos jc_TermInfos = new JC_TermInfos();
				JC_TermInfos jc_TermInfos2 = new JC_TermInfos();
				DataSet list = jc_TermInfos2.GetList(1, string.Format(" SchoolColumnId={0} and IsCurrentTerm=1 ", model.ColumnID), "id");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					jc_TermInfos = jc_TermInfos2.DataTableToList(list.Tables[0])[0];
				}
				jc_MessageRead.MessageId = MessageId;
				jc_MessageRead.UserId = model.UserId;
				jc_MessageRead.ColumnID = new int?(model.ColumnID);
				jc_MessageRead.ColumnPath = model.ColumnPath;
				jc_MessageRead.SchoolYear = jc_TermInfos.SchoolYear;
			}
			return this.Add(jc_MessageRead);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000BB4C File Offset: 0x0000AB4C
		public bool Delete(CodeTable.MessageType messageType, string contentId, Guid userId)
		{
			JC_Message jc_Message = new JC_Message();
			bool result = false;
			JC_Message model = jc_Message.GetModel(messageType, contentId, userId, false);
			if (model != null)
			{
				result = this.dal.Delete(model.Id, userId);
			}
			return result;
		}

		// Token: 0x04000029 RID: 41
		private readonly IJC_MessageRead dal = DataAccess.CreateJC_MessageRead();
	}
}
