using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WeChooz.TechAssessment.Data.Migrations
{
    /// <inheritdoc />
    public partial class ModificationTableJointure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParticipantSession_Participants_ParticipantsId",
                table: "ParticipantSession");

            migrationBuilder.DropForeignKey(
                name: "FK_ParticipantSession_Sessions_SessionsId",
                table: "ParticipantSession");

            migrationBuilder.RenameColumn(
                name: "SessionsId",
                table: "ParticipantSession",
                newName: "SessionId");

            migrationBuilder.RenameColumn(
                name: "ParticipantsId",
                table: "ParticipantSession",
                newName: "ParticipantId");

            migrationBuilder.RenameIndex(
                name: "IX_ParticipantSession_SessionsId",
                table: "ParticipantSession",
                newName: "IX_ParticipantSession_SessionId");

            migrationBuilder.UpdateData(
                table: "Sessions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Date",
                value: new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_ParticipantSession_Participants_ParticipantId",
                table: "ParticipantSession",
                column: "ParticipantId",
                principalTable: "Participants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ParticipantSession_Sessions_SessionId",
                table: "ParticipantSession",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParticipantSession_Participants_ParticipantId",
                table: "ParticipantSession");

            migrationBuilder.DropForeignKey(
                name: "FK_ParticipantSession_Sessions_SessionId",
                table: "ParticipantSession");

            migrationBuilder.RenameColumn(
                name: "SessionId",
                table: "ParticipantSession",
                newName: "SessionsId");

            migrationBuilder.RenameColumn(
                name: "ParticipantId",
                table: "ParticipantSession",
                newName: "ParticipantsId");

            migrationBuilder.RenameIndex(
                name: "IX_ParticipantSession_SessionId",
                table: "ParticipantSession",
                newName: "IX_ParticipantSession_SessionsId");

            migrationBuilder.UpdateData(
                table: "Sessions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Date",
                value: new DateTime(2026, 2, 28, 11, 51, 38, 91, DateTimeKind.Local).AddTicks(8263));

            migrationBuilder.AddForeignKey(
                name: "FK_ParticipantSession_Participants_ParticipantsId",
                table: "ParticipantSession",
                column: "ParticipantsId",
                principalTable: "Participants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ParticipantSession_Sessions_SessionsId",
                table: "ParticipantSession",
                column: "SessionsId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
