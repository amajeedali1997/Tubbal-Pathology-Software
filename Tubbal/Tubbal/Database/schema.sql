-- Tubbal SQLite schema (version 1). Dates are stored as yyyy-MM-dd so that they sort and compare correctly.
CREATE TABLE tbl_user (
    username     VARCHAR(50) NOT NULL PRIMARY KEY COLLATE NOCASE,
    passwordhash VARCHAR(200) NOT NULL,
    dob          VARCHAR(10) NOT NULL,
    usertype     VARCHAR(50) NOT NULL
);
CREATE TABLE tbl_company (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    companyname VARCHAR(50) NOT NULL,
    address     VARCHAR(50),
    city        VARCHAR(50),
    state       VARCHAR(50),
    phone       VARCHAR(50),
    img         BLOB
);
CREATE TABLE tbl_doctor (
    Id      INTEGER PRIMARY KEY,
    docname VARCHAR(50) NOT NULL,
    contact VARCHAR(50),
    comm    INT NOT NULL DEFAULT 0
);
CREATE TABLE tbl_addgroup (
    serialno      INTEGER PRIMARY KEY,
    testgroupname VARCHAR(50) NOT NULL UNIQUE COLLATE NOCASE
);
CREATE TABLE tbl_addtest (
    serialno    INTEGER PRIMARY KEY,
    testname    VARCHAR(50) NOT NULL,
    testgroup   VARCHAR(50) NOT NULL,
    unit        VARCHAR(50) NOT NULL DEFAULT '',
    cost        DECIMAL(18,2) NOT NULL DEFAULT 0,
    normalrange VARCHAR(50) NOT NULL DEFAULT ''
);
CREATE TABLE tbl_addpatient (
    opd         INTEGER PRIMARY KEY,
    date        VARCHAR(10) NOT NULL,
    refby       VARCHAR(50) NOT NULL DEFAULT '',
    accname     VARCHAR(50) NOT NULL DEFAULT '',
    patientname VARCHAR(50) NOT NULL,
    age         INT NOT NULL,
    gender      VARCHAR(50) NOT NULL,
    address     VARCHAR(50) NOT NULL DEFAULT '',
    city        VARCHAR(50) NOT NULL DEFAULT '',
    contact     VARCHAR(50) NOT NULL DEFAULT '',
    nooftest    INT NOT NULL,
    totalcost   DECIMAL(18,2) NOT NULL,
    discount    DECIMAL(18,2) NOT NULL,
    advance     DECIMAL(18,2) NOT NULL,
    netamt      DECIMAL(18,2) NOT NULL,
    status      INT NOT NULL DEFAULT 0,
    paidstatus  INT NOT NULL DEFAULT 0
);
CREATE INDEX ix_patient_date ON tbl_addpatient(date);
CREATE TABLE tbl_patienttest (
    sno         INTEGER PRIMARY KEY AUTOINCREMENT,
    opd         BIGINT NOT NULL REFERENCES tbl_addpatient(opd) ON DELETE CASCADE,
    testname    VARCHAR(50) NOT NULL,
    category    VARCHAR(50) NOT NULL,
    cost        DECIMAL(18,2) NOT NULL,
    unit        VARCHAR(50) NOT NULL DEFAULT '',
    normalrange VARCHAR(50) NOT NULL DEFAULT '',
    result      VARCHAR(50) NOT NULL DEFAULT '',
    notes       VARCHAR(50) NOT NULL DEFAULT ''
);
CREATE INDEX ix_patienttest_opd ON tbl_patienttest(opd);
