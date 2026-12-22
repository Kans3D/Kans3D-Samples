namespace PhysicsSample;
public class Release1 : Release { protected override float Delay => 1f;  }
public class Release2 : Release { protected override float Delay => 1.3f;  }
public class Release3 : Release { protected override float Delay => 1.6f;  }
public class Release4 : Release { protected override float Delay => 1.9f;  }
public class Release5 : Release { protected override float Delay => 2.2f;  }
public class Release6 : BallContacts { protected override float Delay => 0f; protected override float Period => 9f; }
public class Release7 : BallContacts { protected override float Delay => 1.5f; protected override float Period => 9f; }
public class Release8 : BallContacts { protected override float Delay => 3f; protected override float Period => 9f; }
public class Release9 : BallContacts { protected override float Delay => 4.5f; protected override float Period => 9f; }
public class Release10 : BallContacts { protected override float Delay => 6f; protected override float Period => 9f; }
public class Release11 : BallContacts { protected override float Delay => 7.5f; protected override float Period => 9f; }
public class Release12 : Release { protected override float Delay => 1f;  }
