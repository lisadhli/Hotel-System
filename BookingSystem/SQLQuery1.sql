SELECT 
    B.BookingID,
    B.ReferenceNumber,
    B.RoomID,
    R.RoomNumber,
    B.CheckInDate,
    B.CheckOutDate,
    B.Status
FROM Bookings B
LEFT JOIN Rooms R ON B.RoomID = R.RoomID
WHERE 
   B.Status != 'Cancelled'
ORDER BY B.CheckInDate, B.RoomID;