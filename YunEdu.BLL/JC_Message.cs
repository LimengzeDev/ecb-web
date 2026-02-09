using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000029 RID: 41
	public class JC_Message
	{
		// Token: 0x06000297 RID: 663 RVA: 0x0000AEAC File Offset: 0x00009EAC
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000AECC File Offset: 0x00009ECC
		public bool Add(JC_Message model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000AEEC File Offset: 0x00009EEC
		public bool Update(JC_Message model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000AF0C File Offset: 0x00009F0C
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000AF2C File Offset: 0x00009F2C
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000AF54 File Offset: 0x00009F54
		public JC_Message GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000AF74 File Offset: 0x00009F74
		public JC_Message GetModelByCache(Guid Id)
		{
			string cacheKey = "JC_MessageModel-" + Id;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Id);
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
			return (JC_Message)obj;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000B010 File Offset: 0x0000A010
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000B030 File Offset: 0x0000A030
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000B050 File Offset: 0x0000A050
		public List<JC_Message> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000B084 File Offset: 0x0000A084
		public List<JC_Message> DataTableToList(DataTable dt)
		{
			List<JC_Message> list = new List<JC_Message>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Message jc_Message = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Message != null)
					{
						list.Add(jc_Message);
					}
				}
			}
			return list;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000B0FC File Offset: 0x0000A0FC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000B11C File Offset: 0x0000A11C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000B13C File Offset: 0x0000A13C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000B160 File Offset: 0x0000A160
		public bool AddMessage(Guid userId, CodeTable.MessageType messageType, string contentId)
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			aspnet_Membership model = aspnet_Membership.GetModel(userId);
			bool result;
			if (model != null)
			{
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2.Add("columnId", model.ColumnID.ToString());
				dictionary2.Add("columnPath", model.ColumnPath.ToString());
				dictionary.Add(userId.ToString(), dictionary2);
				result = this.dal.AddMessage(userId, messageType.ToString(), contentId, dictionary);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000B200 File Offset: 0x0000A200
		public bool AddMessage(List<string> userList, CodeTable.MessageType messageType, string contentId)
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			foreach (string text in userList)
			{
				if (!string.IsNullOrEmpty(text))
				{
					aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
					if (model != null)
					{
						dictionary.Add(text, new Dictionary<string, string>
						{
							{
								"columnId",
								model.ColumnID.ToString()
							},
							{
								"columnPath",
								model.ColumnPath.ToString()
							}
						});
					}
				}
			}
			return this.dal.AddMessage(userList, messageType.ToString(), contentId, dictionary);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000B2EC File Offset: 0x0000A2EC
		private bool AddMessageByRole(Guid roleId, string columnId, string columnPath, CodeTable.MessageType messageType, string contentId)
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.Add("columnId", columnId);
			dictionary2.Add("columnPath", columnPath);
			dictionary.Add(roleId.ToString(), dictionary2);
			return this.dal.AddMessageByRole(roleId, messageType.ToString(), contentId, dictionary);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000B354 File Offset: 0x0000A354
		public bool AddMessage(CodeTable.MessageType messageType, string contentId, string columnId, string columnPath)
		{
			return this.dal.AddMessage(messageType.ToString(), contentId, columnId, columnPath);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000B380 File Offset: 0x0000A380
		public JC_Message GetModel(CodeTable.MessageType messageType, string contentId, Guid userId, bool unread)
		{
			return this.dal.GetModel(messageType.ToString(), contentId, userId, unread);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000B3AC File Offset: 0x0000A3AC
		public bool AddMessageByClass(Guid classId, CodeTable.MessageType messageType, string contentId)
		{
			JC_StudentInfos jc_StudentInfos = new JC_StudentInfos();
			DataSet list = jc_StudentInfos.GetList("ClassId='" + classId + "'");
			bool result;
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				List<string> list2 = new List<string>();
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list2.Add(dataRow["ID"].ToString());
				}
				result = this.AddMessage(list2, messageType, contentId);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000B4B0 File Offset: 0x0000A4B0
		public JC_Message GetModel(CodeTable.MessageType messageType, string contentId)
		{
			return this.dal.GetModel(messageType.ToString(), contentId);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000B4DC File Offset: 0x0000A4DC
		public bool DeleteMessage(CodeTable.MessageType messageType, string contentId, Guid userId)
		{
			bool result = false;
			JC_Message model = this.GetModel(messageType, contentId, userId, false);
			if (model != null)
			{
				model.IsDelete = true;
				model.DeleteDate = new DateTime?(DateTime.Now);
				result = this.Update(model);
			}
			return result;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000B528 File Offset: 0x0000A528
		public bool DeleteMessage(CodeTable.MessageType messageType, string contentId)
		{
			bool result = false;
			JC_Message model = this.GetModel(messageType, contentId);
			if (model != null)
			{
				model.IsDelete = true;
				model.DeleteDate = new DateTime?(DateTime.Now);
				result = this.Update(model);
			}
			return result;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000B574 File Offset: 0x0000A574
		public bool Delete(CodeTable.MessageType messageType, string contentId)
		{
			return this.dal.Delete(messageType.ToString(), contentId);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000B5A0 File Offset: 0x0000A5A0
		public DataSet GetMessageCount(Guid userId, string messageTypeList, string columnPath)
		{
			return this.dal.GetMessageCount(userId, messageTypeList, columnPath);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000B5C0 File Offset: 0x0000A5C0
		public bool IsRead(Guid userId, string contentId)
		{
			return this.dal.IsRead(userId, contentId);
		}

		// Token: 0x04000028 RID: 40
		private readonly IJC_Message dal = DataAccess.CreateJC_Message();
	}
}
