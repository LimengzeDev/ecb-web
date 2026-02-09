using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000006 RID: 6
	public class ecb_class_honor
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00002E44 File Offset: 0x00001044
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_class_honor");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002EAC File Offset: 0x000010AC
		public bool Add(ecb_class_honor model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_class_honor(");
			stringBuilder.Append("ID,ColumnID,ColumnPath,ClassId,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,CreatDate,LastEditDate,LastEditBy,is_show,is_top)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnID,@ColumnPath,@ClassId,@AwardsName,@TypeCode,@LeveCode,@RankCode,@AwardsDate,@AwardsDesc,@CreatDate,@LastEditDate,@LastEditBy,@is_show,@is_top)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AwardsDate", SqlDbType.DateTime),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@is_show", SqlDbType.Int, 4),
				new SqlParameter("@is_top", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ClassId;
			array[4].Value = model.AwardsName;
			array[5].Value = model.TypeCode;
			array[6].Value = model.LeveCode;
			array[7].Value = model.RankCode;
			array[8].Value = model.AwardsDate;
			array[9].Value = model.AwardsDesc;
			array[10].Value = model.CreatDate;
			array[11].Value = model.LastEditDate;
			array[12].Value = Guid.NewGuid();
			array[13].Value = model.is_show;
			array[14].Value = model.is_top;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000313C File Offset: 0x0000133C
		public bool Update(ecb_class_honor model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_class_honor set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("AwardsName=@AwardsName,");
			stringBuilder.Append("TypeCode=@TypeCode,");
			stringBuilder.Append("LeveCode=@LeveCode,");
			stringBuilder.Append("RankCode=@RankCode,");
			stringBuilder.Append("AwardsDate=@AwardsDate,");
			stringBuilder.Append("AwardsDesc=@AwardsDesc,");
			stringBuilder.Append("CreatDate=@CreatDate,");
			stringBuilder.Append("LastEditDate=@LastEditDate,");
			stringBuilder.Append("LastEditBy=@LastEditBy,");
			stringBuilder.Append("is_show=@is_show,");
			stringBuilder.Append("is_top=@is_top");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AwardsDate", SqlDbType.DateTime),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@is_show", SqlDbType.Int, 4),
				new SqlParameter("@is_top", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ClassId;
			array[3].Value = model.AwardsName;
			array[4].Value = model.TypeCode;
			array[5].Value = model.LeveCode;
			array[6].Value = model.RankCode;
			array[7].Value = model.AwardsDate;
			array[8].Value = model.AwardsDesc;
			array[9].Value = model.CreatDate;
			array[10].Value = model.LastEditDate;
			array[11].Value = model.LastEditBy;
			array[12].Value = model.is_show;
			array[13].Value = model.is_top;
			array[14].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003460 File Offset: 0x00001660
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_class_honor ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000034E0 File Offset: 0x000016E0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_class_honor ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000353C File Offset: 0x0000173C
		public ecb_class_honor GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnID,ColumnPath,ClassId,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,CreatDate,LastEditDate,LastEditBy,is_show,is_top from ecb_class_honor ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_class_honor ecb_class_honor = new ecb_class_honor();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_class_honor result;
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

		// Token: 0x0600001E RID: 30 RVA: 0x000035F4 File Offset: 0x000017F4
		public ecb_class_honor DataRowToModel(DataRow row)
		{
			ecb_class_honor ecb_class_honor = new ecb_class_honor();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_class_honor.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					ecb_class_honor.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_class_honor.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_class_honor.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["AwardsName"] != null)
				{
					ecb_class_honor.AwardsName = row["AwardsName"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					ecb_class_honor.TypeCode = row["TypeCode"].ToString();
				}
				if (row["LeveCode"] != null)
				{
					ecb_class_honor.LeveCode = row["LeveCode"].ToString();
				}
				if (row["RankCode"] != null)
				{
					ecb_class_honor.RankCode = row["RankCode"].ToString();
				}
				if (row["AwardsDate"] != null && row["AwardsDate"].ToString() != "")
				{
					ecb_class_honor.AwardsDate = new DateTime?(DateTime.Parse(row["AwardsDate"].ToString()));
				}
				if (row["AwardsDesc"] != null)
				{
					ecb_class_honor.AwardsDesc = row["AwardsDesc"].ToString();
				}
				if (row["CreatDate"] != null && row["CreatDate"].ToString() != "")
				{
					ecb_class_honor.CreatDate = new DateTime?(DateTime.Parse(row["CreatDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					ecb_class_honor.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					ecb_class_honor.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["is_show"] != null && row["is_show"].ToString() != "")
				{
					ecb_class_honor.is_show = new int?(int.Parse(row["is_show"].ToString()));
				}
				if (row["is_top"] != null && row["is_top"].ToString() != "")
				{
					ecb_class_honor.is_top = new int?(int.Parse(row["is_top"].ToString()));
				}
			}
			return ecb_class_honor;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003A0C File Offset: 0x00001C0C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnID,ColumnPath,ClassId,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,CreatDate,LastEditDate,LastEditBy,is_show,is_top ");
			stringBuilder.Append(" FROM ecb_class_honor ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003A74 File Offset: 0x00001C74
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnID,ColumnPath,ClassId,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,CreatDate,LastEditDate,LastEditBy,is_show,is_top ");
			stringBuilder.Append(" FROM ecb_class_honor ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003B20 File Offset: 0x00001D20
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_class_honor ");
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

		// Token: 0x06000022 RID: 34 RVA: 0x00003B94 File Offset: 0x00001D94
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_class_honor T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003C58 File Offset: 0x00001E58
		public DataSet GetSchool(int ColumnID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [BM_Areas] ");
			bool flag = 1 == 0;
			stringBuilder.Append(" where ColumnID=" + ColumnID);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003CB4 File Offset: 0x00001EB4
		public DataSet GetDetail(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.DictText AS TypeName,c.DictText AS LeveName,d.DictText AS RankName,e.ClassName ");
			stringBuilder.Append(" FROM dbo.ecb_class_honor a LEFT JOIN Site_Dictionary b ON a.TypeCode=b.DictValue AND b.DictTypeId=20 LEFT JOIN Site_Dictionary c ON a.LeveCode=c.DictValue AND c.DictTypeId=22 LEFT JOIN Site_Dictionary d ON a.RankCode=d.DictValue AND d.DictTypeId=23 left join JC_ClassInfos e on a.ClassId=e.ID");
			if (ID != Guid.Empty)
			{
				stringBuilder.Append(" where a.ID='" + ID + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003D20 File Offset: 0x00001F20
		public DataSet showGC(Guid ClassId, string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_ClassInfos ");
			if (ClassId != Guid.Empty)
			{
				stringBuilder.Append(" where ID='" + ClassId + "'");
			}
			if (!string.IsNullOrEmpty(SchoolColumnPath))
			{
				stringBuilder.Append(" and SchoolColumnPath='" + SchoolColumnPath + "'");
			}
			stringBuilder.Append("and SchoolYear='" + ecb_class_honor.getNowYear() + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003DCC File Offset: 0x00001FCC
		public static string getNowYear()
		{
			string text = DateTime.Now.ToString("yyyy");
			string str = (int.Parse(text) - 1).ToString();
			return str + "-" + text;
		}
	}
}
