-- Table to store information about sensor types
CREATE TABLE Sensor (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL
);

-- Table to store environmental readings
CREATE TABLE SensorReading (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    sensorId INTEGER NOT NULL,
    timestamp DATETIME NOT NULL,
    value REAL NOT NULL,
    FOREIGN KEY (sensorId) REFERENCES Sensor(id)
);
