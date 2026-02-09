using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000098 RID: 152
	public class UserMapping
	{
		// Token: 0x06000A11 RID: 2577 RVA: 0x0002D5D8 File Offset: 0x0002C5D8
		public bool Add(UserMapping model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0002D5F8 File Offset: 0x0002C5F8
		public bool Update(UserMapping model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0002D618 File Offset: 0x0002C618
		public bool Delete(int WebSiteID, Guid UserId)
		{
			return this.dal.Delete(WebSiteID, UserId);
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0002D638 File Offset: 0x0002C638
		public UserMapping GetModelByUserId(Guid UserId, int WebSiteID = 0)
		{
			return this.dal.GetModelByUserId(UserId, WebSiteID);
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0002D658 File Offset: 0x0002C658
		public UserMapping GetModelByMapUserName(string userName)
		{
			return this.dal.GetModelByMapUserName(userName);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0002D678 File Offset: 0x0002C678
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0002D698 File Offset: 0x0002C698
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0002D6B8 File Offset: 0x0002C6B8
		public List<UserMapping> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0002D6EC File Offset: 0x0002C6EC
		public List<UserMapping> DataTableToList(DataTable dt)
		{
			List<UserMapping> list = new List<UserMapping>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					UserMapping userMapping = this.dal.DataRowToModel(dt.Rows[i]);
					if (userMapping != null)
					{
						list.Add(userMapping);
					}
				}
			}
			return list;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0002D764 File Offset: 0x0002C764
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0002D784 File Offset: 0x0002C784
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0002D7A4 File Offset: 0x0002C7A4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0002D7C8 File Offset: 0x0002C7C8
		public void UpdateOrAnd(int WebSiteId, Guid UserId, string MapUserId)
		{
			UserMapping modelByUserId = this.GetModelByUserId(UserId, WebSiteId);
			if (modelByUserId == null)
			{
				this.Add(new UserMapping
				{
					WebSiteID = WebSiteId,
					UserId = UserId,
					MapUserId = MapUserId,
					CreateTime = new DateTime?(DateTime.Now)
				});
			}
			else
			{
				modelByUserId.MapUserId = MapUserId;
				this.Update(modelByUserId);
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0002D838 File Offset: 0x0002C838
		public UserMapping GetModelByMapUserName(string userName, int websiteId)
		{
			return this.dal.GetModelByMapUserName(userName, websiteId);
		}

		// Token: 0x04000097 RID: 151
		private readonly IUserMapping dal = DataAccess.CreateUserMapping();
	}
}
