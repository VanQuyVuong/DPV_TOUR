# Legacy Database Reference — DO NOT RUN

This folder contains old SQL/MongoDB candidate artifacts retained for traceability only. The 44-collection design is not the approved new schema. The project owner selected a redesign based on business requirements. Scripts here may create/drop test databases or reflect assumptions that are no longer valid. Do not execute, copy into active init, or use as source of truth without a new review and explicit approval.

Legacy MySQL SQL is not included as an active setup script. The original source snapshot contains `DPV.Analysis/DPV.CSDL.sql`, a 56-table legacy schema with destructive `DROP DATABASE IF EXISTS`; consult the original archive only when needed and never run it against live data.
