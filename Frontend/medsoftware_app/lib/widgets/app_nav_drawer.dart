import 'package:flutter/material.dart';
import '../pages/patients_page.dart';
import '../pages/appointments_page.dart';
import '../pages/payments_page.dart';

class AppNavDrawer extends StatelessWidget {
  final String currentRoute;

  const AppNavDrawer({super.key, required this.currentRoute});

  void _go(BuildContext context, String route) {
    Navigator.pop(context);
    if (currentRoute == route) return;
    Navigator.pushReplacementNamed(context, route);
  }

  @override
  Widget build(BuildContext context) {
    return Drawer(
      child: SafeArea(
        child: Column(
          children: [
            Container(
              width: double.infinity,
              padding: const EdgeInsets.all(16),
              decoration: const BoxDecoration(
                gradient: LinearGradient(
                  colors: [Color(0xFF0F766E), Color(0xFF14B8A6)],
                  begin: Alignment.topLeft,
                  end: Alignment.bottomRight,
                ),
              ),
              child: const Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    'MedSoftware',
                    style: TextStyle(
                      color: Colors.white,
                      fontSize: 22,
                      fontWeight: FontWeight.w700,
                    ),
                  ),
                  SizedBox(height: 4),
                  Text(
                    'Frontend MVP',
                    style: TextStyle(color: Colors.white70),
                  ),
                ],
              ),
            ),
            ListTile(
              leading: const Icon(Icons.people),
              title: const Text('Pacjenci'),
              selected: currentRoute == PatientsPage.routeName,
              onTap: () => _go(context, PatientsPage.routeName),
            ),
            ListTile(
              leading: const Icon(Icons.event_note),
              title: const Text('Wizyty'),
              selected: currentRoute == AppointmentsPage.routeName,
              onTap: () => _go(context, AppointmentsPage.routeName),
            ),
            ListTile(
              leading: const Icon(Icons.payments),
              title: const Text('Płatności'),
              selected: currentRoute == PaymentsPage.routeName,
              onTap: () => _go(context, PaymentsPage.routeName),
            ),
          ],
        ),
      ),
    );
  }
}