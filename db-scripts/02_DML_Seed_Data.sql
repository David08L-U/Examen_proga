-- Poblado de la tabla Restaurante (Exactamente 15 registros)
INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre) VALUES
('Comedor Central', 'Menu del Dia', '07:00:00', '16:00:00'),
('Cafe de Ingenieria', 'Snacks y Cafe', '07:30:00', '21:00:00'),
('Pizza Express Campus', 'Pizzas', '11:00:00', '22:00:00'),
('Sushi Tech', 'Comida Japonesa', '12:00:00', '20:00:00'),
('Burger Lab', 'Hamburguesas', '10:00:00', '22:00:00'),
('Taco Faculty', 'Comida Mexicana', '11:00:00', '19:00:00'),
('Green Salad Bar', 'Ensaladas', '08:00:00', '17:00:00'),
('Pasta Hub', 'Italiana', '12:00:00', '21:00:00'),
('Coffee Break Library', 'Cafeteria', '07:00:00', '22:30:00'),
('Juice Station Gym', 'Jugos y Batidos', '06:00:00', '20:00:00'),
('Sandwich Corner', 'Sandwiches', '08:00:00', '20:00:00'),
('Asian Bowl', 'Comida Asiatica', '11:30:00', '21:00:00'),
('Dessert Oasis', 'Postres', '10:00:00', '19:00:00'),
('Grill Masters', 'Carnes a la Parrilla', '12:00:00', '16:00:00'),
('Vegan Paradise', 'Comida Vegana', '11:00:00', '18:00:00');

-- Poblado de la tabla Pedido (Máximo 5 registros)
INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES
(101, '2025-03-05 12:30:00', 2.50),
(102, '2025-03-05 13:15:00', 0.00),
(103, '2025-03-05 14:00:00', 1.75),
(104, '2025-03-05 18:45:00', 3.00),
(105, '2025-03-05 20:10:00', 1.00);

-- Poblado de la tabla DetallePedido (1 a 3 registros por pedido)
INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES
(1, 201, 2, 15.00), -- Pedido 1
(1, 205, 1, 7.50),
(2, 210, 1, 12.00), -- Pedido 2
(3, 215, 3, 18.00), -- Pedido 3
(3, 220, 1, 5.00),
(3, 202, 2, 10.00),
(4, 208, 1, 14.50), -- Pedido 4
(4, 212, 2, 8.00),
(5, 225, 1, 9.00);  -- Pedido 5
