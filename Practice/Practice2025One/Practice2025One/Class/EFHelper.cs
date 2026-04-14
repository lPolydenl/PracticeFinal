using System;
using Practice2025One.AppData;

namespace Practice2025One.Class
{
    public static class EFHelper
    {
        // Методы для работы с бронированиями (используем навигационные свойства напрямую)
        public static void SetReservationUser(Reservations reservation, Users user)
        {
            if (reservation != null && user != null)
            {
                reservation.Users = user;
                reservation.UserID = user.UserID;
            }
        }
        
        public static void SetReservationRoom(Reservations reservation, Rooms room)
        {
            if (reservation != null && room != null)
            {
                reservation.Rooms = room;
                reservation.RoomID = room.RoomID;
            }
        }
        
        public static void SetReservationStatus(Reservations reservation, ReservationStatuses status)
        {
            if (reservation != null && status != null)
            {
                reservation.ReservationStatuses = status;
                reservation.StatusID = status.StatusID;
            }
        }
        
        public static void SetReservationServiceReservation(ReservationServices reservationService, Reservations reservation)
        {
            if (reservationService != null && reservation != null)
            {
                reservationService.Reservations = reservation;
                reservationService.ReservationID = reservation.ReservationID;
            }
        }
        
        public static void SetReservationServiceService(ReservationServices reservationService, Services service)
        {
            if (reservationService != null && service != null)
            {
                reservationService.Services = service;
                reservationService.ServiceID = service.ServiceID;
            }
        }
    }
}

