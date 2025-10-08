int pinPot = A0;

int valorMin = 664;  
int valorMax = 504;  

void setup() {
  Serial.begin(9600);
}

void loop() {
  int valor = analogRead(pinPot);

  
  int porcentaje = map(valor, valorMin, valorMax, 1, 100);

  
  if (porcentaje < 1) porcentaje = 0;
  if (porcentaje > 100) porcentaje = 100;

  Serial.println(porcentaje);
  delay(500);
}
