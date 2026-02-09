using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000019 RID: 25
	public class ZB_SiteInfo
	{
		// Token: 0x0600014F RID: 335 RVA: 0x00017ED0 File Offset: 0x000160D0
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "ZB_SiteInfo");
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00017EF4 File Offset: 0x000160F4
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_SiteInfo");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00017F58 File Offset: 0x00016158
		public bool Add(ZB_SiteInfo model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4),
				new SqlParameter("@SiteName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@SiteDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ParameterDirection.Output;
			array[1].Value = model.SiteName;
			array[2].Value = model.ParentID;
			array[3].Value = model.SiteDesc;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ColumnId;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUser;
			object obj = DbHelperSQL.RunProcedure("UP_ZB_SiteInfo_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000180B4 File Offset: 0x000162B4
		public bool Update(ZB_SiteInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_SiteInfo set ");
			stringBuilder.Append("SiteName=@SiteName,");
			stringBuilder.Append("ParentID=@ParentID,");
			stringBuilder.Append("SitePath=@SitePath,");
			stringBuilder.Append("SiteDepth=@SiteDepth,");
			stringBuilder.Append("SiteOrder=@SiteOrder,");
			stringBuilder.Append("SiteDesc=@SiteDesc,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@SitePath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SiteDepth", SqlDbType.Int, 4),
				new SqlParameter("@SiteOrder", SqlDbType.Int, 4),
				new SqlParameter("@SiteDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.SiteName;
			array[1].Value = model.ParentID;
			array[2].Value = model.SitePath;
			array[3].Value = model.SiteDepth;
			array[4].Value = model.SiteOrder;
			array[5].Value = model.SiteDesc;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ColumnId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.CreateUser;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00018310 File Offset: 0x00016510
		public object Delete(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ZB_SiteInfo_Delete", parameters, null);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0001834C File Offset: 0x0001654C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_SiteInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000183A8 File Offset: 0x000165A8
		public ZB_SiteInfo GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,SiteName,ParentID,SitePath,SiteDepth,SiteOrder,SiteDesc,ColumnPath,ColumnId,CreateTime,CreateUser from ZB_SiteInfo ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			ZB_SiteInfo zb_SiteInfo = new ZB_SiteInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_SiteInfo result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00018460 File Offset: 0x00016660
		public ZB_SiteInfo DataRowToModel(DataRow row)
		{
			ZB_SiteInfo zb_SiteInfo = new ZB_SiteInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_SiteInfo.Id = int.Parse(row["Id"].ToString());
				}
				if (row["SiteName"] != null)
				{
					zb_SiteInfo.SiteName = row["SiteName"].ToString();
				}
				if (row["ParentID"] != null && row["ParentID"].ToString() != "")
				{
					zb_SiteInfo.ParentID = new int?(int.Parse(row["ParentID"].ToString()));
				}
				if (row["SitePath"] != null)
				{
					zb_SiteInfo.SitePath = row["SitePath"].ToString();
				}
				if (row["SiteDepth"] != null && row["SiteDepth"].ToString() != "")
				{
					zb_SiteInfo.SiteDepth = new int?(int.Parse(row["SiteDepth"].ToString()));
				}
				if (row["SiteOrder"] != null && row["SiteOrder"].ToString() != "")
				{
					zb_SiteInfo.SiteOrder = new int?(int.Parse(row["SiteOrder"].ToString()));
				}
				if (row["SiteDesc"] != null)
				{
					zb_SiteInfo.SiteDesc = row["SiteDesc"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					zb_SiteInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_SiteInfo.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_SiteInfo.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					zb_SiteInfo.CreateUser = new Guid(row["CreateUser"].ToString());
				}
			}
			return zb_SiteInfo;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0001877C File Offset: 0x0001697C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,SiteName,ParentID,SitePath,SiteDepth,SiteOrder,SiteDesc,ColumnPath,ColumnId,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM ZB_SiteInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000187E4 File Offset: 0x000169E4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,SiteName,ParentID,SitePath,SiteDepth,SiteOrder,SiteDesc,ColumnPath,ColumnId,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM ZB_SiteInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00018890 File Offset: 0x00016A90
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_SiteInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00018904 File Offset: 0x00016B04
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_SiteInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000189C8 File Offset: 0x00016BC8
		public string GetSiteName(string id)
		{
			int id2 = 0;
			if (int.TryParse(id, out id2))
			{
				ZB_SiteInfo model = this.GetModel(id2);
				if (model != null)
				{
					return this.GetSiteNameByPath(model.SitePath);
				}
			}
			return string.Empty;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00018A14 File Offset: 0x00016C14
		public object MoveUp(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ZB_SiteInfo_moveup", parameters, null);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00018A50 File Offset: 0x00016C50
		public object MoveDown(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ZB_SiteInfo_movedown", parameters, null);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00018A8C File Offset: 0x00016C8C
		public DataSet ExeclOut(string _where)
		{
			string text = "select case a.ParentID WHEN 0 THEN a.SiteName else (select SiteName from ZB_SiteInfo b where b.Id=a.ParentID) end as '一级地点',\r\n                     case a.ParentID when 0 then '' else a.SiteName end as '二级地点',\r\n                     a.SiteDesc '地点说明' from ZB_SiteInfo a  ";
			if (_where.Trim() != "")
			{
				text = text + " where " + _where;
			}
			text += " order by SiteOrder";
			return DbHelperSQL.Query(text, null);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00018AE0 File Offset: 0x00016CE0
		public string GetSiteNameByPath(string columnPath)
		{
			string text = "";
			string result;
			if (columnPath.Length == 0)
			{
				result = "";
			}
			else
			{
				string[] array = columnPath.Split(new char[]
				{
					'|'
				});
				for (int i = 0; i < array.Length; i++)
				{
					int id = int.Parse(array[i]);
					ZB_SiteInfo model = this.GetModel(id);
					text = text + model.SiteName + " - ";
				}
				if (text != "")
				{
					text = text.Substring(0, text.Length - 3);
				}
				result = text;
			}
			return result;
		}
	}
}
