import 'package:flutter_test/flutter_test.dart';
import 'package:medsoftware_app/main.dart';

void main() {
  testWidgets('App starts and shows patients page', (tester) async {
    await tester.pumpWidget(const MedSoftwareApp());
    await tester.pump();
    expect(find.text('Pacjenci'), findsOneWidget);
  });
}