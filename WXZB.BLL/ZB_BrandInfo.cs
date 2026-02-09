using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000004 RID: 4
	public class ZB_BrandInfo
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00003DA0 File Offset: 0x00001FA0
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "ZB_BrandInfo");
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003DC4 File Offset: 0x00001FC4
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_BrandInfo");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003E28 File Offset: 0x00002028
		public bool Add(ZB_BrandInfo model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4),
				new SqlParameter("@BrandName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@Desc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ParameterDirection.Output;
			array[1].Value = model.BrandName;
			array[2].Value = model.ParentID;
			array[3].Value = model.Desc;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.ColumnId;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUser;
			object obj = DbHelperSQL.RunProcedure("UP_ZB_BrandInfo_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003F84 File Offset: 0x00002184
		public bool Update(ZB_BrandInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_BrandInfo set ");
			stringBuilder.Append("BrandName=@BrandName,");
			stringBuilder.Append("ParentID=@ParentID,");
			stringBuilder.Append("BrandPath=@BrandPath,");
			stringBuilder.Append("BrandDepth=@BrandDepth,");
			stringBuilder.Append("[Order]=@Order,");
			stringBuilder.Append("[Desc]=@Desc,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BrandName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@BrandPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@BrandDepth", SqlDbType.Int, 4),
				new SqlParameter("@Order", SqlDbType.Int, 4),
				new SqlParameter("@Desc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.BrandName;
			array[1].Value = model.ParentID;
			array[2].Value = model.BrandPath;
			array[3].Value = model.BrandDepth;
			array[4].Value = model.Order;
			array[5].Value = model.Desc;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ColumnId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.CreateUser;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000041E0 File Offset: 0x000023E0
		public bool Delete(int Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_ZB_BrandInfo_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004240 File Offset: 0x00002440
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_BrandInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000429C File Offset: 0x0000249C
		public ZB_BrandInfo GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,BrandName,ParentID,BrandPath,BrandDepth,[Order],[Desc],ColumnPath,ColumnId,CreateTime,CreateUser from ZB_BrandInfo ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			ZB_BrandInfo zb_BrandInfo = new ZB_BrandInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_BrandInfo result;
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

		// Token: 0x06000024 RID: 36 RVA: 0x00004354 File Offset: 0x00002554
		public ZB_BrandInfo DataRowToModel(DataRow row)
		{
			ZB_BrandInfo zb_BrandInfo = new ZB_BrandInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_BrandInfo.Id = int.Parse(row["Id"].ToString());
				}
				if (row["BrandName"] != null)
				{
					zb_BrandInfo.BrandName = row["BrandName"].ToString();
				}
				if (row["ParentID"] != null && row["ParentID"].ToString() != "")
				{
					zb_BrandInfo.ParentID = new int?(int.Parse(row["ParentID"].ToString()));
				}
				if (row["BrandPath"] != null)
				{
					zb_BrandInfo.BrandPath = row["BrandPath"].ToString();
				}
				if (row["BrandDepth"] != null && row["BrandDepth"].ToString() != "")
				{
					zb_BrandInfo.BrandDepth = new int?(int.Parse(row["BrandDepth"].ToString()));
				}
				if (row["Order"] != null && row["Order"].ToString() != "")
				{
					zb_BrandInfo.Order = new int?(int.Parse(row["Order"].ToString()));
				}
				if (row["Desc"] != null)
				{
					zb_BrandInfo.Desc = row["Desc"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					zb_BrandInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_BrandInfo.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_BrandInfo.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					zb_BrandInfo.CreateUser = new Guid(row["CreateUser"].ToString());
				}
			}
			return zb_BrandInfo;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004670 File Offset: 0x00002870
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,BrandName,ParentID,BrandPath,BrandDepth,[Order],[Desc],ColumnPath,ColumnId,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM ZB_BrandInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000046D8 File Offset: 0x000028D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,BrandName,ParentID,BrandPath,BrandDepth,[Order],[Desc],ColumnPath,ColumnId,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM ZB_BrandInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004784 File Offset: 0x00002984
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_BrandInfo ");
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

		// Token: 0x06000028 RID: 40 RVA: 0x000047F8 File Offset: 0x000029F8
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
			stringBuilder.Append(")AS Row, T.*  from ZB_BrandInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000048BC File Offset: 0x00002ABC
		public object MoveUp(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ZB_BrandInfo_moveup", parameters, null);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000048F8 File Offset: 0x00002AF8
		public object MoveDown(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_ZB_BrandInfo_movedown", parameters, null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004934 File Offset: 0x00002B34
		public string getBrandNameByPath(string columnPath)
		{
			string text = "";
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			for (int i = 0; i < array.Length; i++)
			{
				int id = int.Parse(array[i]);
				ZB_BrandInfo model = this.GetModel(id);
				text = text + model.BrandName + " - ";
			}
			if (text != "")
			{
				text = text.Substring(0, text.Length - 2);
			}
			return text;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000049C8 File Offset: 0x00002BC8
		public string getBrandNameByPath(int BrandId)
		{
			string result = "";
			ZB_BrandInfo model = this.GetModel(BrandId);
			if (model != null)
			{
				result = this.getBrandNameByPath(model.BrandPath);
			}
			return result;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004A00 File Offset: 0x00002C00
		public DataSet ExeclOut(string _where)
		{
			string text = "select case a.ParentID WHEN 0 THEN a.BrandName else (select BrandName from ZB_BrandInfo b where b.Id=a.ParentID) end as '品牌',\r\n                     case a.ParentID when 0 then '' else a.BrandName end as '型号',\r\n                     a.[Desc] '简介' FROM dbo.ZB_BrandInfo a  ";
			if (_where.Trim() != "")
			{
				text = text + " where " + _where;
			}
			text += " order by [Order]";
			return DbHelperSQL.Query(text, null);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004A54 File Offset: 0x00002C54
		public ZB_BrandInfo GetModel(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,BrandName,ParentID,BrandPath,BrandDepth,[Order],[Desc],ColumnPath,ColumnId,CreateTime,CreateUser from ZB_BrandInfo ");
			stringBuilder.Append(" where " + strWhere);
			ZB_BrandInfo zb_BrandInfo = new ZB_BrandInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			ZB_BrandInfo result;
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
	}
}
