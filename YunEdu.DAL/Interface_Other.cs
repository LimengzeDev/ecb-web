using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;

namespace YunEdu.DAL
{
	// Token: 0x0200000C RID: 12
	public class Interface_Other
	{
		// Token: 0x0600008F RID: 143 RVA: 0x0000E088 File Offset: 0x0000D088
		public DataSet GetModel(string OtherID, string YunEdu_TableName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select YunEdu_TableID from Interface_Other ");
			stringBuilder.Append(" WHERE OtherID=@OtherID AND YunEdu_TableName=@YunEdu_TableName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 255),
				new SqlParameter("@YunEdu_TableName", SqlDbType.NVarChar, 100)
			};
			array[0].Value = OtherID;
			array[1].Value = YunEdu_TableName;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000E108 File Offset: 0x0000D108
		public DataSet GetOther(string YunEdu_TableID, string YunEdu_TableName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select OtherID from Interface_Other ");
			stringBuilder.Append(" WHERE YunEdu_TableID=@YunEdu_TableID AND YunEdu_TableName=@YunEdu_TableName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@YunEdu_TableID", SqlDbType.NVarChar, 255),
				new SqlParameter("@YunEdu_TableName", SqlDbType.NVarChar, 100)
			};
			array[0].Value = YunEdu_TableID;
			array[1].Value = YunEdu_TableName;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000E188 File Offset: 0x0000D188
		public DataSet GetList(string tableName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select * from Interface_Other ");
			stringBuilder.Append(" WHERE YunEdu_TableName=@YunEdu_TableName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@YunEdu_TableName", SqlDbType.NVarChar, 100)
			};
			array[0].Value = tableName;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000E1EC File Offset: 0x0000D1EC
		public DataSet GetAreaList(string areaType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select * from Interface_Other ");
			stringBuilder.Append(" WHERE YunEdu_TableName=@YunEdu_TableName");
			List<SqlParameter> list = new List<SqlParameter>();
			list.Add(new SqlParameter("@YunEdu_TableName", SqlDbType.NVarChar, 100));
			list[0].Value = "BM_Areas";
			if (!string.IsNullOrEmpty(areaType))
			{
				stringBuilder.Append(" and AreaType in (" + areaType + ")");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000E280 File Offset: 0x0000D280
		public int GetBM_Areas_ColumnID(string OtherID)
		{
			int result = 0;
			DataSet model = this.GetModel(OtherID.ToString(), "BM_Areas");
			if (model.Tables[0].Rows.Count > 0)
			{
				int.TryParse(model.Tables[0].Rows[0]["YunEdu_TableID"].ToString(), out result);
			}
			return result;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000E2F8 File Offset: 0x0000D2F8
		public bool AddBM_Area(string OtherID, string areaType, string YunEdu_TableID)
		{
			this.DeleteByOtherId(OtherID, "BM_Areas");
			return this.AddArea(OtherID, areaType, "BM_Areas", YunEdu_TableID);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000E328 File Offset: 0x0000D328
		public int GetDeptId(string OtherID)
		{
			int result = 0;
			DataSet model = this.GetModel(OtherID.ToString(), "JC_Department");
			if (model.Tables[0].Rows.Count > 0)
			{
				int.TryParse(model.Tables[0].Rows[0]["YunEdu_TableID"].ToString(), out result);
			}
			return result;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000E3A0 File Offset: 0x0000D3A0
		public bool AddDept(string OtherID, string YunEdu_TableID)
		{
			this.DeleteByOtherId(OtherID, "JC_Department");
			return this.Add(OtherID, "JC_Department", YunEdu_TableID);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000E3CC File Offset: 0x0000D3CC
		public bool DeleteDept(string OtherID)
		{
			return this.DeleteByOtherId(OtherID, "JC_Department");
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000E3EC File Offset: 0x0000D3EC
		public Guid GetGradeId(string OtherID)
		{
			Guid empty = Guid.Empty;
			DataSet model = this.GetModel(OtherID.ToString(), "JC_GradeInfos");
			if (model.Tables[0].Rows.Count > 0)
			{
				Guid.TryParse(model.Tables[0].Rows[0]["YunEdu_TableID"].ToString(), out empty);
			}
			return empty;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000E468 File Offset: 0x0000D468
		public string GetOtherGradeId(string YunEdu_TableID)
		{
			string result = string.Empty;
			DataSet other = this.GetOther(YunEdu_TableID, "JC_GradeInfos");
			if (other.Tables[0].Rows.Count > 0)
			{
				result = other.Tables[0].Rows[0]["OtherID"].ToString();
			}
			return result;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000E4D8 File Offset: 0x0000D4D8
		public bool AddGrade(string OtherID, string YunEdu_TableID)
		{
			this.DeleteByOtherId(OtherID, "JC_GradeInfos");
			return this.Add(OtherID, "JC_GradeInfos", YunEdu_TableID);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000E504 File Offset: 0x0000D504
		public bool DeleteGradeByYunEdu_TableID(string YunEdu_TableID)
		{
			return this.Delete(YunEdu_TableID, "JC_GradeInfos");
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000E524 File Offset: 0x0000D524
		public Guid GetClassId(string OtherID)
		{
			Guid empty = Guid.Empty;
			DataSet model = this.GetModel(OtherID.ToString(), "JC_ClassInfos");
			if (model.Tables[0].Rows.Count > 0)
			{
				Guid.TryParse(model.Tables[0].Rows[0]["YunEdu_TableID"].ToString(), out empty);
			}
			return empty;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000E5A0 File Offset: 0x0000D5A0
		public string GetOtherClassId(string YunEdu_TableID)
		{
			string result = string.Empty;
			DataSet other = this.GetOther(YunEdu_TableID, "JC_ClassInfos");
			if (other.Tables[0].Rows.Count > 0)
			{
				result = other.Tables[0].Rows[0]["OtherID"].ToString();
			}
			return result;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000E610 File Offset: 0x0000D610
		public bool AddClass(string OtherID, string YunEdu_TableID)
		{
			this.DeleteByOtherId(OtherID, "JC_ClassInfos");
			return this.Add(OtherID, "JC_ClassInfos", YunEdu_TableID);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000E63C File Offset: 0x0000D63C
		public bool DeleteClass(string OtherID)
		{
			return this.DeleteByOtherId(OtherID, "JC_ClassInfos");
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000E65C File Offset: 0x0000D65C
		public Guid GetYunEdu_TableID(string OtherID, string YunEdu_TableName)
		{
			Guid empty = Guid.Empty;
			DataSet model = this.GetModel(OtherID.ToString(), YunEdu_TableName);
			if (model.Tables[0].Rows.Count > 0)
			{
				Guid.TryParse(model.Tables[0].Rows[0]["YunEdu_TableID"].ToString(), out empty);
			}
			return empty;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000E6D4 File Offset: 0x0000D6D4
		public bool Add(string OtherID, string YunEdu_TableName, string YunEdu_TableID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Interface_Other(OtherID,YunEdu_TableName,YunEdu_TableID)");
			stringBuilder.Append("values(@OtherID,@YunEdu_TableName,@YunEdu_TableID)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 255),
				new SqlParameter("@YunEdu_TableName", SqlDbType.NVarChar, 100),
				new SqlParameter("@YunEdu_TableID", SqlDbType.NVarChar, 255)
			};
			array[0].Value = OtherID;
			array[1].Value = YunEdu_TableName;
			array[2].Value = YunEdu_TableID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000E78C File Offset: 0x0000D78C
		public bool AddArea(string OtherID, string areaType, string YunEdu_TableName, string YunEdu_TableID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Interface_Other(OtherID,YunEdu_TableName,YunEdu_TableID,AreaType)");
			stringBuilder.Append("values(@OtherID,@YunEdu_TableName,@YunEdu_TableID,@AreaType)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 255),
				new SqlParameter("@YunEdu_TableName", SqlDbType.NVarChar, 100),
				new SqlParameter("@YunEdu_TableID", SqlDbType.NVarChar, 255),
				new SqlParameter("@AreaType", SqlDbType.NVarChar, 2)
			};
			array[0].Value = OtherID;
			array[1].Value = YunEdu_TableName;
			array[2].Value = YunEdu_TableID;
			array[3].Value = areaType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000E860 File Offset: 0x0000D860
		public bool Delete(string YunEdu_TableID, string YunEdu_TableName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE Interface_Other WHERE YunEdu_TableID=@YunEdu_TableID AND YunEdu_TableName=@YunEdu_TableName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@YunEdu_TableID", SqlDbType.NVarChar, 255),
				new SqlParameter("@YunEdu_TableName", SqlDbType.NVarChar, 100)
			};
			array[0].Value = YunEdu_TableID;
			array[1].Value = YunEdu_TableName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000E8F0 File Offset: 0x0000D8F0
		public bool DeleteByOtherId(string otherId, string YunEdu_TableName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE Interface_Other WHERE OtherID=@OtherID AND YunEdu_TableName=@YunEdu_TableName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OtherID", SqlDbType.NVarChar, 255),
				new SqlParameter("@YunEdu_TableName", SqlDbType.NVarChar, 100)
			};
			array[0].Value = otherId;
			array[1].Value = YunEdu_TableName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
